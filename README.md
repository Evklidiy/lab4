# AutoPartsMVC — Система управления складом автозапчастей
[![Build MVC Project](https://github.com/Evklidiy/lab4/actions/workflows/main.yml/badge.svg)](https://github.com/Evklidiy/lab4/actions/workflows/main.yml)

Лабораторная работа №4 по дисциплине "Разработка приложений баз данных".  
**Тема:** Разработка моделей и контроллеров ASP.NET MVC приложения баз данных.

## 📋 Описание проекта
Проект представляет собой веб-приложение на платформе **ASP.NET Core 8.0 MVC**. 
Приложение реализует управление складом автозапчастей, включая работу с поставщиками, поставками и товарной номенклатурой. Данные хранятся в реляционной базе данных MS SQL Server.

**Вариант задания:**
*   **Предметная область (№41):** Склад автозапчастей.
*   **Расчетный вариант (№13):** Время кэширования `2 * 13 + 240 = 266` секунд.

## 🚀 Основной функционал

1.  **Архитектура MVC:**
    *   Реализованы контроллеры (`Controllers`), представления (`Views`) и модели (`Models`).
    *   Используется механизм внедрения зависимостей (Dependency Injection).

2.  **Работа с Базой Данных (Entity Framework Core):**
    *   Используется подход **Code First**.
    *   Настроены связи "Один-ко-многим" (например, Поставщик -> Поставки).
    *   Реализован вывод связанных данных (вместо ID поставщика выводится его имя).
    *   База данных развернута на удаленном хостинге **MonsterASP.net**.

3.  **Middleware и Инициализация:**
    *   Разработан компонент `DbInitializerMiddleware` для автоматического наполнения базы тестовыми данными при запуске приложения.

4.  **Кэширование (Cache Profiles):**
    *   Настроен глобальный профиль кэширования `CachingVariant13` в `Program.cs`.
    *   Контроллеры используют атрибут `[ResponseCache(CacheProfileName = "CachingVariant13")]`.
    *   Время хранения данных в кэше: **266 секунд**.

## 🛠 Технологии
*   **Платформа:** .NET 8.0 (C#)
*   **Фреймворк:** ASP.NET Core MVC
*   **ORM:** Entity Framework Core
*   **База данных:** Microsoft SQL Server
*   **CI/CD:** GitHub Actions (автоматическая сборка проекта)

## ⚙️ Настройка и запуск

1.  Клонируйте репозиторий:
    ```bash
    git clone https://github.com/Evklidiy/lab4.git
    ```
2.  Откройте проект в **Visual Studio 2022**.
3.  Настройте строку подключения в `appsettings.json`:
    ```json
    "ConnectionStrings": {
      "DefaultConnection": "Server=db37030.public.databaseasp.net; Database=db37030; User Id=db37030; Password=9f-S=8Wg6i!N; Encrypt=True; TrustServerCertificate=True; MultipleActiveResultSets=True;"
    }
    ```
4.  Примените миграции (если база пустая):
    ```powershell
    Update-Database
    ```
5.  Запустите проект (F5).

## 📄 Структура базы данных
*   **SpareParts** (Запчасти)
*   **Suppliers** (Поставщики)
*   **SupplyBatches** (Поставки) — *имеет связь с Suppliers*
*   **SupplyItems** (Позиции поставки) — *имеет связи с SupplyBatches и SpareParts*

---
*Выполнил: Студент группы [ИТП-31], [Плевако Алексей Михайлович]*
