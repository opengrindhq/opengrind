"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_stones(rng):
    return {"stones": [rng.int(1, 10_000) for _ in range(N)]}


def all_at_limit(rng):
    # Every stone is 10,000, so every removal adds the same amount to the total.
    return {"stones": [10_000] * N}


def skewed_threes(rng):
    # Every stone but the last is a multiple of 3, drawn at random; the last one is a 1.
    return {"stones": [3 * rng.int(1, 3_333) for _ in range(N - 1)] + [1]}
