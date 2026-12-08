"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def all_distinct(rng):
    # Each value from 1 to 100,000 exactly once, in a random order.
    return {"arr": [1, 100_000] + rng.sample(range(2, 100_000), N - 2)}


def heavy_repeats(rng):
    # Only three values, so almost every position repeats one of them.
    return {"arr": [rng.int(1, 3) for _ in range(N)]}


def all_max(rng):
    return {"arr": [100_000] * N}


def sixty_four_distinct(rng):
    # 64 different values: the answer is 2 to the 64th, past what a 64-bit integer holds.
    return {"arr": list(range(1, 65))}
