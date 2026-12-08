"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_spread(rng):
    positions = sorted(rng.sample(range(0, 200_001), N))
    fruits = [[p, rng.int(1, 10_000)] for p in positions]
    return {"fruits": fruits, "start_pos": rng.int(0, 200_000), "k": rng.int(0, 200_000)}


def dense_even(rng):
    # Every second spot from 0 to 199,998, each with the largest amount.
    fruits = [[2 * i, 10_000] for i in range(N)]
    return {"fruits": fruits, "start_pos": 100_000, "k": 200_000}


def short_budget(rng):
    positions = sorted(rng.sample(range(0, 200_001), N))
    fruits = [[p, rng.int(1, 10_000)] for p in positions]
    return {"fruits": fruits, "start_pos": rng.int(0, 200_000), "k": rng.int(1, 3_000)}
