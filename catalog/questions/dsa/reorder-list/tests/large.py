"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000


def big_random(rng):
    return {"head": [rng.int(1, 1000) for _ in range(N)]}


def big_ramp(rng):
    return {"head": [i * 1000 // N + 1 for i in range(N)]}


def big_odd(rng):
    return {"head": [rng.int(1, 1000) for _ in range(N - 1)]}
