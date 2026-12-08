"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def large_random(rng):
    return {"nums": [rng.int(1, 1000000) for _ in range(N)], "x": rng.int(1, 1000000)}


def large_alternating(rng):
    # Even and odd values alternate, and every switch costs the most it can. Walking only the even values wins.
    return {"nums": [1000000 if i % 2 == 0 else 999999 for i in range(N)], "x": 1000000}


def large_small_penalty(rng):
    return {"nums": [rng.int(1, 1000000) for _ in range(N)], "x": 1}
