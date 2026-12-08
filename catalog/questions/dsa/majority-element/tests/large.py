"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 50_000
TOP = 1_000_000_000


def planted_random(rng):
    value = rng.int(-TOP, TOP)
    others = [rng.int(-TOP, TOP) for _ in range(N // 2 - 1)]
    rng.shuffle(others)
    return {"nums": others + [value] * (N // 2 + 1)}


def all_same(rng):
    return {"nums": [TOP] * N}


def planted_negative(rng):
    others = [rng.int(-TOP, TOP) for _ in range(24_999)]
    rng.shuffle(others)
    return {"nums": others + [-TOP] * 25_000}
