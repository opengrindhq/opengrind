"""Generators for large tests. Each takes the harness's seeded `rng` and returns arguments by name."""


def max_size_sorted(rng):
    return {"nums": [i for i in range(1, 1001)]}


def max_size_random(rng):
    return {"nums": [rng.int(500, 1000) for _ in range(1000)]}


def max_size_fail(rng):
    return {"nums": [1000 - i for i in range(1000)]}
