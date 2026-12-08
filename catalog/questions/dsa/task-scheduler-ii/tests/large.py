"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_mix(rng):
    # Forty task types, so every type comes back often, and a random space that sometimes forces long waits.
    return {"tasks": [rng.int(1, 40) for _ in range(N)], "space": rng.int(1, N)}


def cycle_mix(rng):
    # Types repeat in a fixed cycle of a thousand, with the space just under one cycle.
    return {"tasks": [i % 1000 + 1 for i in range(N)], "space": 1000}


def all_same(rng):
    # One type at the largest value, with the largest space: the answer passes 32 bits.
    return {"tasks": [1_000_000_000] * N, "space": N}
