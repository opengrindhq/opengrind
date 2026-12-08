"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_small(rng):
    n = rng.int(5, 12)
    return {"nums": [rng.int(1, 64) for _ in range(n)], "k": rng.int(1, 200)}


def random_large(rng):
    # 100,000 values up to 10^9, and a random k up to 10^9.
    return {"nums": [rng.int(1, 1000000000) for _ in range(100000)], "k": rng.int(1, 1000000000)}


def powers_large(rng):
    # Powers of two in a repeating cycle, so the parts ending anywhere pick up many distinct ORs.
    return {"nums": [1 << (i % 30) for i in range(100000)], "k": rng.int(1, 1000000000)}


def huge_all_equal(rng):
    # 100,000 copies of the largest value, with k at its smallest.
    return {"nums": [1000000000] * 100000, "k": 1}
