"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_day(rng):
    trains = []
    for _ in range(3000):
        a = rng.int(0, 1438)
        d = rng.int(a + 1, 1439)
        trains.append([a // 60 * 100 + a % 60, d // 60 * 100 + d % 60, rng.int(1, 3000)])
    return {"trains": trains, "platforms": 3000}


def crowded_platform(rng):
    trains = []
    for _ in range(3000):
        a = rng.int(0, 1400)
        d = min(1439, a + rng.int(1, 40))
        trains.append([a // 60 * 100 + a % 60, d // 60 * 100 + d % 60, 1])
    return {"trains": trains, "platforms": 1}


def edge_day(rng):
    trains = []
    for i in range(3000):
        a = 0 if i % 2 == 0 else rng.int(0, 1438)
        d = rng.int(1, 1439) if i % 2 == 0 else 1439
        trains.append([a // 60 * 100 + a % 60, d // 60 * 100 + d % 60, rng.int(1, 50)])
    return {"trains": trains, "platforms": 50}
