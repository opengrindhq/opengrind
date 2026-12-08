"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_medium(rng):
    return {"nums": [rng.int(0, 1000) for _ in range(50)], "k": rng.int(1, 1225)}


def random_big(rng):
    return {"nums": [rng.int(0, 1000000) for _ in range(10000)], "k": rng.int(1, 49995000)}


def largest_k(rng):
    # k counts every pair, so the answer is the widest gap between any two values.
    return {"nums": [rng.int(0, 1000000) for _ in range(10000)], "k": 10000 * 9999 // 2}


def clustered_big(rng):
    return {"nums": [rng.int(0, 50) for _ in range(10000)], "k": rng.int(1, 5000)}
