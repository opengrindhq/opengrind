"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def small_random(rng):
    return {"values": [rng.int(-20, 20) for _ in range(12)]}


def random_row(rng):
    return {"values": [rng.int(-1_000, 1_000) for _ in range(N)]}


def all_max(rng):
    return {"values": [1_000] * N}


def all_min(rng):
    return {"values": [-1_000] * N}


def alternating(rng):
    return {"values": [1_000 if i % 2 == 0 else -1_000 for i in range(N)]}
