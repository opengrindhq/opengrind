"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_stream(rng):
    capacity = rng.int(1, 5)
    refill = rng.int(1, 3)
    t = 0
    stamps = []
    for _ in range(100000):
        t += rng.int(0, 1500)
        stamps.append(t)
    return {"capacity": capacity, "refill_per_second": refill, "timestamps": stamps}


def dense_burst(rng):
    capacity = rng.int(1, 5)
    refill = rng.int(1, 3)
    t = 0
    stamps = []
    for _ in range(100000):
        t += rng.int(0, 1)
        stamps.append(t)
    return {"capacity": capacity, "refill_per_second": refill, "timestamps": stamps}


def spread_stream(rng):
    t = 0
    stamps = []
    for _ in range(100000):
        t = min(1000000000, t + rng.int(0, 18000))
        stamps.append(t)
    stamps[-1] = 1000000000
    return {"capacity": 1000, "refill_per_second": 1000, "timestamps": stamps}
