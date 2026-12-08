"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def sixty_ones(rng):
    return {"nums": [1] * 60, "k": 30}


def max_small_random(rng):
    return {"nums": [rng.int(1, 30) for _ in range(100)], "k": 100}


def max_wide_random(rng):
    return {"nums": [rng.int(1, 10_000) for _ in range(100)], "k": 100}


def max_all_big(rng):
    return {"nums": [10_000] * 100, "k": 100}
