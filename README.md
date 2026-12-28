
# Dreamine.MVVM.ViewModels

[![CI](https://github.com/CodeMaru-Dreamine/Dreamine.MVVM.ViewModels/actions/workflows/ci.yml/badge.svg)](https://github.com/CodeMaru-Dreamine/Dreamine.MVVM.ViewModels/actions/workflows/ci.yml)
[![Quality Gate](https://sonarcloud.io/api/project_badges/measure?project=CodeMaru-Dreamine_Dreamine.MVVM.ViewModels&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=CodeMaru-Dreamine_Dreamine.MVVM.ViewModels)
[![Security](https://sonarcloud.io/api/project_badges/measure?project=CodeMaru-Dreamine_Dreamine.MVVM.ViewModels&metric=security_rating)](https://sonarcloud.io/summary/new_code?id=CodeMaru-Dreamine_Dreamine.MVVM.ViewModels)
[![Coverage](https://sonarcloud.io/api/project_badges/measure?project=CodeMaru-Dreamine_Dreamine.MVVM.ViewModels&metric=coverage)](https://sonarcloud.io/summary/new_code?id=CodeMaru-Dreamine_Dreamine.MVVM.ViewModels)
![.NET Standard 2.1](https://img.shields.io/badge/.NET%20Standard-2.1-512BD4.svg)

[![License](https://img.shields.io/github/license/CodeMaru-Dreamine/Dreamine.MVVM.ViewModels)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-8-512BD4)](https://dotnet.microsoft.com/)
[![NuGet](https://img.shields.io/nuget/v/Dreamine.MVVM.ViewModels)](https://www.nuget.org/packages/Dreamine.MVVM.ViewModels)
[![Downloads](https://img.shields.io/nuget/dt/Dreamine.MVVM.ViewModels)](https://www.nuget.org/packages/Dreamine.MVVM.ViewModels)

[![Docs](https://img.shields.io/badge/Docs-dreamine.kr-2496ED)](https://dreamine.kr/libraries?lang=en)
[![Guide](https://img.shields.io/badge/Guide-dreamine.kr-2496ED)](https://dreamine.kr/guide?lang=en)
[![Playground](https://img.shields.io/badge/Playground-dreamine.kr-6F42C1)](https://dreamine.kr/playground?lang=en)
[![Book](https://img.shields.io/badge/Book-MVVM%20Architecture-black)](https://bookk.co.kr/bookStore/69c0f1b41461ec1ae849a0f6)

Base ViewModel infrastructure for the Dreamine MVVM framework.

This package provides the foundational components required to build ViewModels in applications that use the Dreamine MVVM architecture.

[➡️ 한국어 문서 보기](./README_ko.md)

---

## Install 1.1.0 and try it

This branch targets net8.0 + netstandard2.1. Build the .NET Standard target with C# 8. SDK 9 and 10 applications consume the compatible .NET 8 asset.

Check that your configured source contains the version below. Before publication, use a local feed containing the build. The NuGet badge links to the published versions.

```sh
dotnet add package Dreamine.MVVM.ViewModels --version 1.1.0
```

### Example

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

### Upgrade and release notes

Commands check eligibility before execution. Detaching a CanExecuteChanged handler also removes it from undelivered notifications. End a shared model only after its final owner releases it.

No public member was removed. Check the following when migrating.

### Troubleshooting

Create UI commands on the target synchronization context. A worker thread cannot infer the destination UI loop.

## Purpose

`Dreamine.MVVM.ViewModels` defines the base structures used when implementing ViewModels in the Dreamine ecosystem.

It serves as the core layer where ViewModel-related patterns and conventions are defined.

Typical responsibilities include:

- base ViewModel abstractions
- common MVVM patterns
- integration with Dreamine commands and bindings
- infrastructure for property notification

---

## Design Goals

The ViewModel layer follows the principles used across the Dreamine framework.

Design objectives:

- minimal dependencies
- clear MVVM separation
- lightweight base classes
- compatibility with source generators and command systems

The goal is to keep ViewModels simple while enabling powerful framework features.

---

## Architecture Role

Within the Dreamine MVVM ecosystem this package represents the **ViewModel Layer**.

```
Dreamine.MVVM.Interfaces
        ↑
Dreamine.MVVM.Commands
        ↑
Dreamine.MVVM.ViewModels
        ↑
Application ViewModels
```

Application-level ViewModels typically inherit from classes defined in this package.

---

## Installation

```bash
dotnet add package Dreamine.MVVM.ViewModels
```

Or add to the project file:

```xml
<PackageReference Include="Dreamine.MVVM.ViewModels" Version="1.1.0" />
```

---

## Requirements

- .NET 8.0 / .NET Standard 2.1

---

## License

MIT License
