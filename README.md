# Лабораторная работа № 4. Прототип 3D Survival Horror

Игра от первого лица на Godot и C#. Цель игрока — собрать восемь записок в двух квартирах и избежать встречи с Призраком. Вариант задания — `ILockable`. Один ключ открывает дверь между квартирами, второй — дневник.

## Запуск

1. Установите Godot **4.7.2 .NET** с поддержкой C# и .NET SDK 8. Проект использует `Godot.NET.Sdk/4.7.2`, `net8.0` и рендерер Forward+.
2. В менеджере проектов Godot выберите «Импорт» и укажите [project.godot](project.godot). Дождитесь импорта ресурсов.
3. Соберите проект кнопкой сборки в редакторе или выполните `dotnet build` в папке с `learning-project-4.csproj`. При первом восстановлении пакетов может потребоваться интернет.
4. Нажмите **F5**. Откроется [главная сцена](scenes/scene.tscn). После победы или поражения выйдите по Esc и запустите игру заново.

## Управление

| Ввод | Действие |
| --- | --- |
| W, A, S, D | Перемещение |
| Мышь | Обзор и наведение на предмет |
| E | Подобрать ключ, открыть или закрыть дверь, начать или закончить чтение |
| Кнопка Close | Закрыть окно чтения |
| Левая кнопка мыши | Удар по цели в пределах луча камеры |
| Esc | Выйти из игры, в том числе с экрана результата |

Во время чтения игрок стоит на месте, но Призрак продолжает двигаться. Записка засчитывается при закрытии текста. Книги и дневник можно читать повторно.

## Сцены и компоненты

В [scenes](scenes) хранятся сцены, в [resources](resources) — модели и материалы. Скрипты находятся в [scripts](scripts), контракты взаимодействия — в [scripts/Interface](scripts/Interface), компоненты движения и видимости — в [scripts/Components](scripts/Components).

Основные узлы главной сцены и прикреплённые классы показаны ниже. Вспомогательные узлы моделей и коллизий опущены.

```text
Node3D (scene.tscn)
├── CharacterBody3D (player.tscn, Player)
│   ├── Camera3D
│   │   └── RayCast3D
│   └── CanvasLayer (PlayerHud)
│       ├── LabelNotes, LabelItemsNumber, CameraLabel
│       ├── ReadMenu
│       └── Result
├── Apartment
│   ├── Sketchfab_Scene, Sketchfab_Scene2
│   └── Door, Door2, Door3 (Door.tscn)
│       ├── DoorHinge/Door/CharacterBody3D (Door)
│       └── AnimationPlayer
├── DoorKey, DiaryKey (Key.tscn, Key)
├── Diary (Diary.tscn, Diary)
├── Book, Book2, Book3 (book.tscn, Book)
├── Note1 … Note8 (Note.tscn, Note)
├── Chair, Chair2 … Chair5 (chair.tscn, Chair)
├── PatrolPoints
│   └── West, Hall, North, South, East (Marker3D)
└── GhostEnemy (GhostEnemy.tscn)
    ├── MeshInstance3D/Nose
    ├── MoveComponent
    ├── VisibilityComponent
    └── Contact
```

| Класс | За что отвечает |
| --- | --- |
| Player | Обрабатывает ввод, направляет взаимодействие первому объекту под лучом, хранит идентификаторы ключей и записок, завершает игру. |
| PlayerHud | Показывает подсказку, счётчик, текст для чтения и результат. |
| Key | Передаёт игроку KeyId и исчезает со сцены. |
| Door | Проверяет замок и запускает анимацию. Запертую дверь нельзя разрушить. |
| Diary | Проверяет ключ перед чтением. Использует ту же модель, что и книга, и отдельную подсказку. |
| Book | Открывает текст и остаётся на месте после чтения. |
| Note | После чтения передаёт игроку свой идентификатор и удаляется. |
| Chair | Теряет здоровье при попадании и удаляется при нулевом здоровье. |
| GhostEnemy | Выбирает между погоней, атакой предмета и патрулём. Обрабатывает контакт с игроком и попадания. |
| VisibilityComponent | Ищет тела в сфере и проверяет прямую видимость лучом. Приоритет получает игрок, затем ближайший видимый разрушаемый предмет. Запертая дверь исключена из целей. |
| MoveComponent | Поворачивает Призрака к цели, перемещает его сквозь препятствия и отсчитывает время замедления. |

## UML-диаграмма классов

Сплошная стрелка с треугольником обозначает наследование, пунктирная с треугольником — реализацию интерфейса. Ромб находится со стороны владельца компонента. Пунктирные стрелки без треугольника показывают использование.

```mermaid
classDiagram
    direction TB
    class IInteractable {
        <<interface>>
        +string TooltipText
        +GetTooltip() string
        +Interact(Node interactingObject)
    }
    class ICollectible {
        <<interface>>
        +Collect(Node collectObject)
    }
    class IReadable {
        <<interface>>
        +string Text
        +Read(Node readingObject)
        +Close(Node readingObject)
    }
    class IDamageable {
        <<interface>>
        +float Health
        +ReceiveDamage(float damage)
    }
    class ILockable {
        <<interface>>
        +bool IsLocked
        +string RequiredKeyId
        +string LockedTooltipText
        +TryUnlock(Player player) bool
    }
    IInteractable <|-- ICollectible
    IInteractable <|-- IReadable
    IInteractable <|-- IDamageable
    IInteractable <|-- ILockable
    ICollectible <|.. Key
    ICollectible <|.. Note
    IReadable <|.. Note
    IReadable <|.. Book
    IReadable <|.. Diary
    ILockable <|.. Diary
    ILockable <|.. Door
    IDamageable <|.. Door
    IDamageable <|.. Chair
    IDamageable <|.. GhostEnemy
    StaticBody3D <|-- Key
    StaticBody3D <|-- Note
    StaticBody3D <|-- Book
    StaticBody3D <|-- Diary
    StaticBody3D <|-- Chair
    CharacterBody3D <|-- Door
    CharacterBody3D <|-- Player
    CharacterBody3D <|-- GhostEnemy
    CanvasLayer <|-- PlayerHud
    Node <|-- MoveComponent
    Area3D <|-- VisibilityComponent
    Player *-- PlayerHud
    Player ..> IInteractable
    Player ..> IDamageable
    Player ..> IReadable
    Player ..> ILockable
    GhostEnemy *-- MoveComponent
    GhostEnemy *-- VisibilityComponent
    GhostEnemy ..> Player
    GhostEnemy ..> IDamageable
```

## Проверка механик

1. **Замки.** На старте посмотрите на пол перед собой. Для проверки отказа сначала оставьте ключ на месте и подойдите к центральной двери в точке X = 6,47 и Z = 3,44. Нажмите E. Дверь останется запертой. Вернитесь за ключом, подберите его и снова нажмите E у двери. Она откроется. Следующие нажатия закрывают и открывают дверь без повторной проверки ключа.
2. **Дневник.** За дверью пройдите мимо второго ключа к дневнику в точке X = 6,25 и Z = 7. Ключ от двери к нему не подходит. Подберите второй ключ в точке X = 6,7 и Z = 4,9. Откройте дневник и прочитайте его дважды. Счётчик записок останется прежним.
3. **Чтение и победа.** Проверьте разные тексты трёх книг. Закройте одну записку кнопкой Close, другую клавишей E. Каждая исчезает и прибавляет единицу. При 7/8 игра продолжается, при 8/8 появляется экран победы.
4. **Урон.** Ударьте один из пяти предметов мебели дважды. При стандартных значениях два удара по 5 единиц исчерпают 10 единиц здоровья.
5. **Погоня.** Подойдите к Призраку на открытом участке в пределах 5 м. Отступите за сплошную стену. Призрак потеряет игрока, хотя его капсула останется видна благодаря отключённой проверке глубины. Он может пройти сквозь стену и снова заметить игрока.
6. **Патруль и атака.** Наблюдайте из-за стены. В отсутствие видимого игрока Призрак атакует доступные разрушаемые предметы. Когда целей нет, он выбирает случайную точку из PatrolPoints.
7. **Замедление и поражение.** Попадите по Призраку левой кнопкой мыши. На 2 секунды скорость снизится с 1,65 до 0,825 м/с. Повторный удар обновит таймер. Контакт с капсулой завершает игру поражением, в том числе во время чтения.

### Где искать записки

Координаты X и Z округлены до десятых. Высота определяется положением предмета в сцене.

| Записка | X | Z |
| --- | ---: | ---: |
| Note1 | −3,5 | 0,5 |
| Note2 | 12,4 | −1,9 |
| Note3 | 3,0 | −1,7 |
| Note4 | 5,7 | 0,3 |
| Note5 | 6,0 | 8,6 |
| Note6 | 10,0 | 5,6 |
| Note7 | 14,0 | 8,5 |
| Note8 | 15,0 | 4,7 |

## Настройка в инспекторе

- У экземпляров Book, Note и Diary поле **Text** поддерживает несколько строк. **Tooltip Text** задаёт подсказку.
- У двери и дневника **Is Locked** включает замок. **Required Key Id** должен совпадать с **Key Id** ключа. В проекте используются `door` и `diary`.
- У Player параметр **Required Notes** задаёт цель. При добавлении записок обновите её вручную. Скорость, чувствительность мыши, угол обзора по вертикали и урон задаются там же.
- У GhostEnemy настраиваются **Damage**, **Attack Interval**, **Slow Duration** и ссылка **Patrol Points**. Узел MoveComponent задаёт скорость, дистанцию атаки и множитель замедления. Радиус обзора задаёт ресурс SphereShape3D внутри VisibilityComponent.
