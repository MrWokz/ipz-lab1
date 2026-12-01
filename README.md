# Лабораторна робота №1. Встановлення Unity, C# та середовищ розробки

**Мета:** налаштувати середовище (Unity Hub, Unity Editor, Rider), створити перший проєкт і скрипт на C#.

## Середовище
- Unity Hub 4.0, **Unity 6.3 LTS (6000.3.29f1)**, JetBrains Rider 2026.2, .NET SDK 10.

## Що реалізовано
- Проєкт `Lab01_IntroToUnity`; папка `Assets/Scripts`.
- `HelloWorld.cs` — виводить в Console `Hello Unity World!` у `Start()`; прикріплений до Cube.
- **Самостійна робота:** сцена `Assets/Scenes/MyFirstScene.unity` з об'єктами Cube, Sphere, Plane та скрипт `RotateObject.cs`, який повільно обертає Cube (швидкість налаштовується в Inspector).

## Як перевірити
1. Відкрити теку проєкту в Unity Hub (Unity 6.3 LTS).
2. Відкрити сцену `Assets/Scenes/MyFirstScene`, натиснути **Play**.
3. У вікні Console з'явиться `Hello Unity World!`, куб повільно обертається.
