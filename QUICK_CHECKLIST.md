# Быстрый Чек-Лист: Преодоление бордюров

## ✅ Что уже сделано в коде:

- [x] Добавлена система `HandleStepClimbing()` для автоматического подъема
- [x] Улучшены параметры Rigidbody для стабильности
- [x] Параметры прыжка адаптированы для препятствий
- [x] Множественные raycast для проверки земли

## 🔧 Что нужно сделать в Unity Editor:

### Шаг 1: Physics Material
- [ ] Выберите `Assets/PlayerPhysics.physicMaterial`
- [ ] Установите: Friction = 0, Bounciness = 0
- [ ] На Player → Capsule Collider → Material = PlayerPhysics.physicMaterial

### Шаг 2: Настройка Colliders
- [ ] Player Capsule Collider:
  - Radius: 0.4-0.5
  - Height: 2
- [ ] Все объекты дороги/бордюра должны иметь Collider

### Шаг 3: Layer Setup
- [ ] Дорога и бордюр → Layer: "Ground"
- [ ] Player → Ground Layer Mask: выберите только "Ground"

### Шаг 4: Rigidbody Settings
- [ ] Body Type: Dynamic
- [ ] Mass: 1
- [ ] Drag: 0
- [ ] Collision Detection: Continuous
- [ ] Constraints: Freeze Rotation X, Y, Z

### Шаг 5: Параметры движения (в Inspector)
- [ ] Ground Check Distance: 0.3
- [ ] Step Height: 0.5
- [ ] Step Climb Speed: 3

## 🧪 Тестирование:

1. Нажмите **G** в игре для проверки Ground Check
2. Попытайтесь залезть на бордюр - должно работать автоматически
3. Проверьте, что не проваливается сквозь землю

## 📊 Диагностика (нажмите G в Play Mode):

```
✓ isGrounded: true (при стоянии на земле)
✓ Hit Object: Road/Curb (название объекта)
✗ Если показывает false или другой Layer → нужно проверить настройки
```

## 💡 Если не работает:

1. **Не залезает на бордюр:**
   - Увеличьте stepHeight (0.6-0.7)
   - Увеличьте Capsule Collider radius (0.5)

2. **Застревает на краях:**
   - Проверьте Friction = 0 на материале
   - Убедитесь Layer дороги = "Ground"

3. **Проваливается:**
   - Проверьте, есть ли Collider на всех объектах
   - Убедитесь Body Type = Dynamic для Player
