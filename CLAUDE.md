# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

WPF desktop application for managing field definition master data (項目定義マスタメンテナンス). It allows CRUD operations on `sys_japan_field_setting` and `sys_input_check` tables in a PostgreSQL database.

## Build Commands

```bash
# Build
dotnet build 河口サポート項目定義メンテ.sln

# Run
dotnet run --project 河口サポート項目定義メンテ/河口サポート項目定義メンテ.csproj

# Publish
dotnet publish -c Release
```

## Technology Stack

- .NET 9.0 WPF (Windows-only)
- ReactiveProperty for MVVM data binding
- Npgsql for PostgreSQL database access
- Dark theme UI (ThemeMode="Dark")

## Architecture

### MVVM Pattern
- **Views**: `MainWindow.xaml`, `DetailWindow.xaml` - WPF windows with code-behind for UI event handling
- **ViewModels**: `MainViewModel`, `DetailViewModel` - use ReactiveProperty for two-way binding with `.Value` syntax
- **Models**: Entities (`FieldSettingEntity`, `InputCheckEntity`) and Repository pattern

### Database Layer
- `DatabaseService`: Static connection factory for PostgreSQL (hardcoded connection string)
- `IKoumokuRepository` / `KoumokuRepository`: Repository interface and implementation with raw SQL queries

### Key Tables
- `sys_japan_field_setting`: Field definitions (field_name is primary key)
- `sys_input_check`: Input validation rules per program (composite key: program_id + field_name)

### Data Flow
1. MainWindow displays field list with search filters (program ID, field name, label)
2. DetailWindow handles create/edit with two tabs: field definition and input checks
3. Repository uses transactions for save/delete operations involving both tables

## Code Conventions

- Japanese namespace and class comments are common
- ReactiveProperty bindings use `.Value` suffix in XAML (e.g., `{Binding FieldName.Value}`)
- ViewModels implement `IDisposable` with `CompositeDisposable` for cleanup
- Views subscribe to ViewModel events (`OnNewRequested`, `OnEditRequested`, `OnCloseRequested`) for dialog navigation
