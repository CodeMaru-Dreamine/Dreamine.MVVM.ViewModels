using System;
using System.Windows.Input;

namespace Dreamine.MVVM.ViewModels
{
	/// <summary>
	/// 매개변수가 없는 기본 RelayCommand 구현입니다.
	/// ViewModel에서 ICommand 바인딩용으로 사용됩니다.
	/// </summary>
	public sealed class RelayCommand : ICommand
	{
		private readonly Action _execute;
		private readonly Func<bool>? _canExecute;

		private readonly CanExecuteNotifications _notifications = new CanExecuteNotifications();

		/// <summary>
		/// RelayCommand 생성자
		/// </summary>
		/// <param name="execute">실행 메서드</param>
		/// <param name="canExecute">실행 가능 여부 판단 메서드 (선택)</param>
		public RelayCommand(Action execute, Func<bool>? canExecute = null)
		{
			// Argument 검증
			_execute = execute ?? throw new ArgumentNullException(nameof(execute));
			_canExecute = canExecute;
		}

		/// <summary>
		/// 현재 명령이 실행 가능한지를 나타냅니다.
		/// </summary>
		/// <param name="parameter">명령 실행에 사용될 파라미터 (사용하지 않음)</param>
		/// <returns>명령이 실행 가능한 경우 true, 그렇지 않으면 false</returns>
		public bool CanExecute(object? parameter)
		{
			// canExecute 미지정 시 항상 실행 가능
			return _canExecute?.Invoke() ?? true;
		}

		/// <summary>
		/// 명령을 실행합니다.
		/// </summary>
		/// <param name="parameter">명령 실행에 사용될 파라미터 (사용하지 않음)</param>
		public void Execute(object? parameter)
		{
			if (CanExecute(parameter))
				_execute();
		}

		/// <summary>
		/// 명령의 실행 가능 상태가 변경될 때 발생하는 이벤트입니다.
		/// </summary>
		public event EventHandler? CanExecuteChanged
		{
			add => _notifications.Add(value);
			remove => _notifications.Remove(value);
		}

		/// <summary>
		/// CanExecute 상태를 수동으로 갱신합니다.
		/// UI 스레드가 아닌 스레드에서 호출되더라도 UI 스레드로 안전하게 마샬링합니다.
		/// </summary>
		public void RaiseCanExecuteChanged() => _notifications.Raise(this);
	}

	/// <summary>
	/// 제네릭 RelayCommand 구현입니다. 매개변수를 사용하는 경우 사용됩니다.
	/// </summary>
	/// <typeparam name="T">매개변수 타입</typeparam>
	public sealed class RelayCommand<T> : ICommand
	{
		private readonly Action<T> _execute;
		private readonly Func<T, bool>? _canExecute;

		private readonly CanExecuteNotifications _notifications = new CanExecuteNotifications();

		/// <summary>
		/// RelayCommand 생성자
		/// </summary>
		/// <param name="execute">실행 메서드</param>
		/// <param name="canExecute">실행 가능 여부 판단 메서드 (선택)</param>
		public RelayCommand(Action<T> execute, Func<T, bool>? canExecute = null)
		{
			// Argument 검증
			_execute = execute ?? throw new ArgumentNullException(nameof(execute));
			_canExecute = canExecute;
		}

		/// <summary>
		/// 명령이 현재 실행 가능한지를 결정합니다.
		/// </summary>
		/// <param name="parameter">명령 실행에 전달된 파라미터. <typeparamref name="T"/>로 변환됩니다.</param>
		/// <returns>명령이 실행 가능하면 true, 그렇지 않으면 false</returns>
		public bool CanExecute(object? parameter)
		{
			return TryGetParameter(parameter, out var value) && (_canExecute?.Invoke(value) ?? true);
		}

		/// <summary>
		/// 명령을 실행합니다.
		/// </summary>
		/// <param name="parameter">명령 실행에 전달된 파라미터. <typeparamref name="T"/>로 변환됩니다.</param>
		public void Execute(object? parameter)
		{
			if (!TryGetParameter(parameter, out var value))
			{
				// 기존 직접 호출의 형식 오류와 조건식 지정 시 무동작 계약을 보존합니다.
				if (_canExecute != null)
					return;

				throw new ArgumentException($"Command parameter is not assignable to {typeof(T).FullName}.", nameof(parameter));
			}

			if (_canExecute?.Invoke(value) != false)
				_execute(value);
		}

		/// <summary>
		/// 명령의 실행 가능 상태가 변경되었음을 알리는 이벤트입니다.
		/// UI 바인딩 요소는 이 이벤트를 통해 CanExecute 상태를 다시 평가합니다.
		/// </summary>
		public event EventHandler? CanExecuteChanged
		{
			add => _notifications.Add(value);
			remove => _notifications.Remove(value);
		}

		/// <summary>
		/// CanExecute 상태를 수동으로 갱신합니다.
		/// UI 스레드가 아닌 스레드에서 호출되더라도 UI 스레드로 안전하게 마샬링합니다.
		/// </summary>
		public void RaiseCanExecuteChanged() => _notifications.Raise(this);

		/// <summary>
		/// ICommand parameter를 <typeparamref name="T"/>로 안전하게 변환합니다.
		/// </summary>
		/// <param name="parameter">원본 파라미터</param>
		/// <param name="value">변환 결과</param>
		/// <returns>변환 성공 시 true, 실패 시 false</returns>
		private static bool TryGetParameter(object? parameter, out T value)
		{
			// null 처리
			if (parameter is null)
			{
				// 참조 타입 또는 Nullable이면 default 허용
				if (default(T) is null)
				{
					value = default!;
					return true;
				}

				// non-nullable value type은 null 불가
				value = default!;
				return false;
			}

			// 이미 T면 그대로 사용
			if (parameter is T t)
			{
				value = t;
				return true;
			}

			// 타입 불일치
			value = default!;
			return false;
		}
	}
}
