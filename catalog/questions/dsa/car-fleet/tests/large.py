"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
TARGET = 1_000_000


def random_cars(rng):
    return {
        "target": TARGET,
        "position": rng.sample(range(0, TARGET), N),
        "speed": [rng.int(1, 1_000_000) for _ in range(N)],
    }


def equal_speed_cars(rng):
    # Every car at the same speed: no car ever catches another, so every car is its own fleet.
    return {"target": TARGET, "position": rng.sample(range(0, TARGET), N), "speed": [1_000_000] * N}


def ascending_cars(rng):
    # Cars spaced evenly, each one a little faster than the car behind it.
    return {
        "target": TARGET,
        "position": [i * 10 for i in range(N)],
        "speed": [500_000 + i * 5 for i in range(N)],
    }
