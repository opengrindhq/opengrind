"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 20_000


def random_ages(rng):
    return {"ages": [rng.int(1, 120) for _ in range(N)]}


def all_120(rng):
    return {"ages": [120] * N}


def mostly_old(rng):
    return {"ages": [rng.int(60, 120) for _ in range(N)]}
