"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 30


def random_stones(rng):
    return {"stones": [rng.int(1, 1000) for _ in range(N)]}


def small_stones(rng):
    # A random number of stones with small weights, so many smashes end in ties.
    count = rng.int(2, N)
    return {"stones": [rng.int(1, 20) for _ in range(count)]}


def extremes(rng):
    # Only the lightest and the heaviest weights allowed.
    return {"stones": [1000 if rng.int(0, 1) else 1 for _ in range(N)]}
