
# Dreamine.MVVM.ViewModels

[![CI](https://github.com/CodeMaru-Dreamine/Dreamine.MVVM.ViewModels/actions/workflows/ci.yml/badge.svg)](https://github.com/CodeMaru-Dreamine/Dreamine.MVVM.ViewModels/actions/workflows/ci.yml)
[![Quality Gate](https://sonarcloud.io/api/project_badges/measure?project=CodeMaru-Dreamine_Dreamine.MVVM.ViewModels&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=CodeMaru-Dreamine_Dreamine.MVVM.ViewModels)
[![Security](https://sonarcloud.io/api/project_badges/measure?project=CodeMaru-Dreamine_Dreamine.MVVM.ViewModels&metric=security_rating)](https://sonarcloud.io/summary/new_code?id=CodeMaru-Dreamine_Dreamine.MVVM.ViewModels)
[![Coverage](https://sonarcloud.io/api/project_badges/measure?project=CodeMaru-Dreamine_Dreamine.MVVM.ViewModels&metric=coverage)](https://sonarcloud.io/summary/new_code?id=CodeMaru-Dreamine_Dreamine.MVVM.ViewModels)
![.NET Standard 2.1](https://img.shields.io/badge/.NET%20Standard-2.1-512BD4.svg)

[![라이선스](https://img.shields.io/github/license/CodeMaru-Dreamine/Dreamine.MVVM.ViewModels)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-8-512BD4)](https://dotnet.microsoft.com/)
[![NuGet](https://img.shields.io/nuget/v/Dreamine.MVVM.ViewModels)](https://www.nuget.org/packages/Dreamine.MVVM.ViewModels)
[![다운로드](https://img.shields.io/nuget/dt/Dreamine.MVVM.ViewModels)](https://www.nuget.org/packages/Dreamine.MVVM.ViewModels)

[![문서](https://img.shields.io/badge/%EB%AC%B8%EC%84%9C-dreamine.kr-2496ED)](https://dreamine.kr/libraries)
[![가이드](https://img.shields.io/badge/%EA%B0%80%EC%9D%B4%EB%93%9C-dreamine.kr-2496ED)](https://dreamine.kr/guide)
[![플레이그라운드](https://img.shields.io/badge/%ED%94%8C%EB%A0%88%EC%9D%B4%EA%B7%B8%EB%9D%BC%EC%9A%B4%EB%93%9C-dreamine.kr-6F42C1)](https://dreamine.kr/playground)
[![도서](https://img.shields.io/badge/%EB%8F%84%EC%84%9C-%EB%AC%B4%EB%84%88%EC%A7%80%EC%A7%80_%EC%95%8A%EB%8A%94_%EA%B5%AC%EC%A1%B0%EB%A5%BC_%EB%A7%8C%EB%93%9C%EB%8A%94_%EB%B2%95-black)](https://bookk.co.kr/bookStore/69c0f1b41461ec1ae849a0f6)

Dreamine MVVM 프레임워크에서 사용하는 **ViewModel 기반 인프라 패키지**입니다.

이 패키지는 Dreamine MVVM 아키텍처에서 ViewModel을 구현하기 위한 기본 구조를 제공합니다.

[➡️ English Version](./README.md)

---

## 1.1.0 설치 및 빠른 시작

이 브랜치의 대상은 net8.0 + netstandard2.1입니다. .NET Standard 대상은 C# 8로 빌드합니다. SDK 9와 10의 앱은 호환되는 .NET 8 자산을 사용합니다.

패키지 원본에서 아래 버전이 제공되는지 먼저 확인하세요. 공개 전에는 해당 버전을 포함한 로컬 피드를 사용합니다. 공개 버전은 상단 NuGet 배지에서 확인할 수 있습니다.

```sh
dotnet add package Dreamine.MVVM.ViewModels --version 1.1.0
```

### 예제

```csharp
using Dreamine.MVVM.ViewModels;

internal static class Order
{
    internal static int Add()
    {
        int total = 0;
        var add = new RelayCommand<int>(n => total += n, n => n > 0);
        add.Execute(-1);
        add.Execute(7);
        return total;
    }
}
```

```mermaid
flowchart LR
    Screen --> ViewModels
```

### 업그레이드와 변경 사항

명령은 실행 직전에 실행 가능 여부를 확인합니다. CanExecuteChanged 구독 해제는 대기 중인 알림에도 반영됩니다. 공유 모델은 최종 소유자가 종료합니다.

기존 공개 멤버를 제거하지 않았습니다. 이전 버전에서 올릴 때 아래 사항을 확인하세요.

### 문제 해결

UI 명령은 해당 UI 스레드에서 생성하세요. 작업 스레드에서는 알림을 보낼 화면을 알 수 없습니다.

## 목적

`Dreamine.MVVM.ViewModels`는 Dreamine 생태계에서 ViewModel을 작성할 때 사용하는 기본 구조를 정의합니다.

이 레이어는 MVVM 패턴에서 ViewModel 역할을 담당하는 핵심 구성 요소입니다.

주요 역할:

- 기본 ViewModel 구조 제공
- MVVM 패턴 지원
- Command 시스템과의 연동
- Property 변경 알림 구조 지원

---

## 설계 목표

Dreamine 프레임워크 전반에서 사용하는 설계 원칙을 따릅니다.

설계 목표:

- 최소 의존성
- 명확한 MVVM 계층 분리
- 가벼운 기본 클래스
- Source Generator 및 Command 시스템과의 호환

ViewModel을 단순하게 유지하면서 프레임워크 기능을 확장할 수 있도록 설계되었습니다.

---

## Dreamine MVVM 구조 내 위치

```
Dreamine.MVVM.Interfaces
        ↑
Dreamine.MVVM.Commands
        ↑
Dreamine.MVVM.ViewModels
        ↑
Application ViewModels
```

실제 애플리케이션의 ViewModel은 이 패키지의 기본 클래스를 기반으로 작성됩니다.

---

## 설치

```bash
dotnet add package Dreamine.MVVM.ViewModels
```

또는 프로젝트 파일에 직접 추가합니다.

```xml
<PackageReference Include="Dreamine.MVVM.ViewModels" Version="1.1.0" />
```

---

## 요구 사항

- .NET 8.0 / .NET Standard 2.1

---

## License

MIT License
