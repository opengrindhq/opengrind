"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_bits(rng):
    return {"binary": "".join("01"[rng.int(0, 1)] for _ in range(N))}


def all_ones(rng):
    return {"binary": "1" * N}


def alternating_long(rng):
    return {"binary": "10" * (N // 2)}
