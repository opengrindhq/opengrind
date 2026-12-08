"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 1000


def random_array(rng):
    return {"nums": [rng.int(1, 1000) for _ in range(N)]}


def all_top(rng):
    return {"nums": [1000] * N}


def ramp(rng):
    return {"nums": [i + 1 for i in range(N)]}
