# MP-KT16-2025

## КТ №16 Параллельная и фоновая сборка мусора

> Edit `.csproj` to switch between concurrent gc (on/off) and server/workstation gc

### Задание 1. Результат. Concurrent GC - on/off. 2000 iterations

### `ConcurrentGarbageCollection = true/false`

| generation | default | no concurrent gc |
|:----------:|---------|-----------------:|
|    gen0    | 565.977 |          558.254 |
|    gen1    | 574.835 |          560.364 |
|    gen2    | 513.873 |          499.201 |

### Задание 2. server vs workstation gc

### `ServerGarbageCollection = true`

![25-09-08_19-45-48.png](static/25-09-08_19-45-48.png)

### `ServerGarbageCollection = false`

![25-09-08_19-47-14.png](static/25-09-08_19-47-14.png)

![25-09-08_19-47-35.png](static/25-09-08_19-47-35.png)

### Задание 3. NoGCRegion

![25-09-08_19-48-05.png](static/25-09-08_19-48-05.png)
