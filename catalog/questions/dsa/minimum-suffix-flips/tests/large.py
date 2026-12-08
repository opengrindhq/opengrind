"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_bits(rng):
    return {"target": "".join("01"[rng.int(0, 1)] for _ in range(N))}


def alternating(rng):
    return {"target": "10" * (N // 2)}


def all_ones(rng):
    return {"target": "1" * N}
