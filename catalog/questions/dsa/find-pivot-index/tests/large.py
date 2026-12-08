"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_row(rng):
    return {"nums": [rng.int(-1000, 1000) for _ in range(N)]}


def mirror_row(rng):
    # A block, then a middle number, then the same block reversed: the middle position balances.
    block = [rng.int(-1000, 1000) for _ in range(4_999)]
    return {"nums": block + [rng.int(-1000, 1000)] + list(reversed(block))}


def zeros_row(rng):
    return {"nums": [0] * N}
