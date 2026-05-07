# Настройка преодоления бордюров - пошаговая инструкция

## Обновленный код PlayerMove.cs

Код уже обновлен с добавлением:
- **HandleStepClimbing()** - автоматическое преодоление низких препятствий (бордюров)
- Параметры:
  - `stepHeight = 0.5f` - максимальная высота преодолеваемого препятствия
  - `stepClimbSpeed = 3f` - скорость подъема

## Необходимые настройки в Unity Editor

### 1. Настройка Physics Material (ОЧЕНЬ ВАЖНО!)

**Цель:** Предотвратить застревание на краях бордюров

**Шаги:**
1. В проекте найдите `Assets/PlayerPhysics.physicMaterial`
2. Выберите его и в Inspector установите:
   - **Friction: 0** (убрать трение)
   - **Bounciness: 0** (без отскока)
   - **Friction Combine: Minimum**
   - **Bounce Combine: Minimum**

3. В сцене выберите Player (Capsule с PlayerMovement скриптом)
4. На компоненте **Capsule Collider** выберите Material → `PlayerPhysics.physicMaterial`

### 2. Настройка Capsule Collider

**На Player:**
1. Выберите Player объект в сцене
2. В Inspector найдите **Capsule Collider**
3. Установите параметры:
   - **Center: (0, 0, 0)** - центр по середине
   - **Radius: 0.4** (может быть 0.35-0.5 в зависимости от модели)
   - **Height: 2** (должна соответствовать playerHeight в скрипте)
   - **Direction: Y-Axis**

**ВАЖНО:** Radius не должен быть слишком маленьким, иначе коллайдер цепляется за края!

### 3. Проверка Layer Mask

**На всех объектах в сцене:**

1. **Player:**
   - Layer: "Player" или "Default"
   - Rigidbody → Body Type: Dynamic

2. **Дорога и бордюры:**
   - Layer: **"Ground"** (ОБЯЗАТЕЛЬНО!)
   - Должны быть Static или иметь Rigidbody → Body Type: Static
   - Должны иметь Collider (Box, Mesh или Capsule)

3. **В PlayerMove.cs скрипт:**
   - В Inspector → Ground Layer выберите только "Ground"

### 4. Настройка Rigidbody Player

**На компоненте Rigidbody:**
1. **Mass: 1** (или 0.8-1.2)
2. **Drag: 0** (управляется скриптом через groundDrag)
3. **Angular Drag: 0.05**
4. **Collision Detection: Continuous** (уже установлено)
5. **Constraints:**
   - ✓ Freeze Rotation X
   - ✓ Freeze Rotation Y
   - ✓ Freeze Rotation Z

### 5. Настройка параметров движения

**В Inspector на Player → PlayerMovement скрипт:**

```
Movement:
  - moveSpeed: 7 (или 6-8)
  - groundDrag: 5 (или 4-6)

Jumping:
  - jumpForce: 5 (или 4.5-6)
  - jumpCooldown: 0.25
  - airMultiplier: 0.4

Ground Check:
  - playerHeight: 2 (соответствует Height capsule collider)
  - groundCheckDistance: 0.3
  - groundLayer: Ground (выберите в dropdown)

Ledge Climbing:
  - stepHeight: 0.5 (высота бордюра для преодоления)
  - stepClimbSpeed: 3 (скорость подъема)
  - raycastLength: 1.5
```

## Проверка работы

### Тестирование в Play Mode:

1. **Кнопка G** - диагностика проверки земли:
   - `isGrounded` должен быть true при стоянии на земле
   - Должен показывать наименование объекта, на котором стоит персонаж

2. **Попытайтесь переместиться на бордюр:**
   - Персонаж должен автоматически подняться
   - При прыжке с разбегом должен легко преодолевать препятствия

3. **Если не работает:**
   - Проверьте Layer дороги/бордюра - должен быть "Ground"
   - Проверьте Capsule Collider radius - может быть слишком маленький
   - Проверьте, применен ли PlayerPhysics.physicMaterial на Player collider

## Решение проблем

### Персонаж всё ещё застревает:
- Увеличьте `radius` Capsule Collider (попробуйте 0.45-0.5)
- Уменьшите `height` немного или измените центр
- Убедитесь, что Friction на PhysicsMaterial = 0

### Не может залезть на бордюр:
- Увеличьте `stepHeight` (попробуйте 0.6-0.7)
- Увеличьте `stepClimbSpeed` (попробуйте 4-5)
- Проверьте, что raycast попадает на верхнюю поверхность препятствия

### Проваливается сквозь землю:
- Проверьте, что у всех объектов земли есть Collider
- На Player Rigidbody установите Body Type: Dynamic (не Kinematic)
- Увеличьте Physics.defaultSolverIterations в Project Settings

## Рекомендуемые значения для разных сценариев

### Низкие бордюры (15-20 см):
```
stepHeight: 0.3
stepClimbSpeed: 2.5
jumpForce: 4.5
```

### Средние бордюры (30-50 см):
```
stepHeight: 0.5 (текущие)
stepClimbSpeed: 3
jumpForce: 5
```

### Высокие препятствия (60+ см):
```
stepHeight: 0.7
stepClimbSpeed: 3.5
jumpForce: 6
```

## Дополнительные оптимизации

1. **Если персонаж "скользит" по бордюрам:**
   - Увеличьте groundDrag (попробуйте 6-7)

2. **Если прыжок слишком высокий:**
   - Уменьшите jumpForce (попробуйте 4-4.5)

3. **Если управление вялое:**
   - Уменьшите groundDrag (попробуйте 3-4)
   - Увеличьте moveSpeed (попробуйте 8-9)
