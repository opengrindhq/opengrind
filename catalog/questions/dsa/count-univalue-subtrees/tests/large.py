"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 1000


def all_same(rng):
    # One value everywhere: every subtree counts.
    return {"root": [6] * N}


def small_values(rng):
    return {"root": [rng.int(0, 2) for _ in range(N)]}


def edge_values(rng):
    return {"root": [1000 if rng.int(0, 1) == 0 else -1000 for _ in range(N)]}
