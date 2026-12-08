# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_big(rng):
    return {
        "land_start": [rng.int(0, 100_000) for _ in range(N)],
        "land_duration": [rng.int(1, 100_000) for _ in range(N)],
        "water_start": [rng.int(0, 100_000) for _ in range(N)],
        "water_duration": [rng.int(1, 100_000) for _ in range(N)],
    }


def rising_big(rng):
    # Start times rise one by one, so rides open gradually and the waiting rule matters throughout.
    return {
        "land_start": [i for i in range(N)],
        "land_duration": [rng.int(1, 100_000) for _ in range(N)],
        "water_start": [i for i in range(N)],
        "water_duration": [rng.int(1, 100_000) for _ in range(N)],
    }


def all_max(rng):
    # Every value at the limit: the largest possible finish times.
    return {
        "land_start": [100_000] * N,
        "land_duration": [100_000] * N,
        "water_start": [100_000] * N,
        "water_duration": [100_000] * N,
    }
