"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 10000


def random_list(rng):
    return {"head": [rng.int(1, 10 ** 9) for _ in range(N)]}


def decreasing_list(rng):
    # Distinct values, falling along the list.
    return {"head": sorted(rng.sample(range(1, 10 ** 9 + 1), N), reverse=True)}


def equal_list(rng):
    return {"head": [10 ** 9] * N}
