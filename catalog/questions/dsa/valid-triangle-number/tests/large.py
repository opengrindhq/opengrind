"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_short(rng):
    return {"nums": [rng.int(0, 1000) for _ in range(60)]}


def random_max(rng):
    return {"nums": [rng.int(0, 1000) for _ in range(1000)]}


def all_max(rng):
    # Every length at the limit: all C(1000, 3) sets are triangles.
    return {"nums": [1000] * 1000}


def distinct_falling(rng):
    # 1000 different lengths, listed from longest to shortest.
    return {"nums": sorted(rng.sample(range(0, 1001), 1000), reverse=True)}
