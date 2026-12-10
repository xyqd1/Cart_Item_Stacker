# Cart Item Stacker (Fix for MelonLoader 0.7.4 / Il2CppInterop 1.6.0)

![MelonLoader](https://img.shields.io/badge/MelonLoader-0.7.4-brightgreen)
![Game](https://img.shields.io/badge/Game-Data%20Center%20Simulator-blue)
![Version](https://img.shields.io/badge/Version-1.2.0--fix-orange)

Пересобранная и исправленная версия мода **Cart Item Stacker** (оригинальный автор: `Gamareth`) для игры **Data Center Simulator** под актуальный **MelonLoader 0.7.4** (`Il2CppInterop 1.6.0`).

## Что исправлено

В оригинальной сборке под `Il2CppInterop 1.5.1` возникала ошибка:
```text
System.Security.VerificationException: Method Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase.Cast: type argument 'T' violates the constraint of type parameter 'T'.
   at UnityEngine.Component.GetComponentInChildren[T](Boolean includeInactive)
```

В этой версии:
- Проект пересобран под свежие сборки из `MelonLoader\net6` и `MelonLoader\Il2CppAssemblies`.
- Вызовы `GetComponentInChildren<T>(includeInactive: true)` заменены на не-generic `GetComponentInChildren(Il2CppType.Of<T>(), includeInactive)?.TryCast<T>()`.
- Обновлено обращение к `additionalPositions` и `additionalRotations` в `ModuleTrayLayout.cs`.

## Как скачать и установить

### 1. Установка MelonLoader
1. Скачай установщик **MelonLoader** с [официального сайта](https://melonwiki.xyz/#/) или [GitHub Releases](https://github.com/LavaGang/MelonLoader/releases) (нужна версия `0.7.4` или выше).
2. Запусти установщик, выбери исполняемый файл игры (`Data Center.exe`) и нажми **Install**.
3. Запусти игру один раз и дождись главного меню, затем закрой её - MelonLoader автоматически сгенерирует нужные папки `Mods/`, `UserData/` и `Il2CppAssemblies/` (`Il2CppInterop`).

### 2. Установка мода
1. Скачай готовый файл `CartItemStacker.dll` со страницы [Releases](https://github.com/xyqd1/mod-datacentersimulator-Cart_Item_Stacker/releases) (или из папки `Releases/` в репозитории).
2. Скопируй `CartItemStacker.dll` в папку с модами игры:
   ```text
   <Папка игры>\Data Center\Mods\CartItemStacker.dll
   ```
3. Открой файл конфигурации (появится после первого запуска):
   ```text
   <Папка игры>\Data Center\UserData\CartItemStacker.cfg
   ```
   и обязательно выставь:
   ```ini
   AutoUpdateFromWorkshop = false
   ```
   Иначе мод при запуске/закрытии игры перезапишет пропатченную DLL оригиналом из Steam Workshop.
