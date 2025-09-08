# MP-KT16-2025

## КТ №16 Параллельная и фоновая сборка мусора

> Edit `.csproj` to switch between concurrent gc (on/off) and server/workstation gc

### Задание 1. Результат. Concurrent GC - on/off. 2000 iterations

| generation | default | no concurrent gc |
|:----------:|---------|-----------------:|
|    gen0    | 565.977 |          558.254 |
|    gen1    | 574.835 |          560.364 |
|    gen2    | 513.873 |          499.201 |


