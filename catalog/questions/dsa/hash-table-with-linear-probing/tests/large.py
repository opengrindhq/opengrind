"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_small(rng):
    return {"keys": [rng.int(0, 10**9) for _ in range(200)]}


def random_full(rng):
    return {"keys": [rng.int(0, 10**9) for _ in range(N)]}


def one_starting_slot(rng):
    # Every key is a multiple of N, so each one starts at slot 0 and walks past everything before it.
    return {"keys": [N * rng.int(0, 10**6) for _ in range(N)]}


def same_huge_key(rng):
    return {"keys": [10**9] * N}
