"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 1000


def random_costs(rng):
    return {"nums": [rng.int(1, 1_000_000) for _ in range(N)]}


def all_top(rng):
    return {"nums": [1_000_000] * N}


def falling(rng):
    return {"nums": [1_000_000 - 1000 * i for i in range(N)]}
