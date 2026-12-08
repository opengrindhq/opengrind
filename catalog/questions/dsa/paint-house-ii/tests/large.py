"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""


def max_random_k20(rng):
    return {"costs": [[rng.int(1, 20) for _ in range(20)] for _ in range(100)]}


def max_random_k2(rng):
    return {"costs": [[rng.int(1, 20) for _ in range(2)] for _ in range(100)]}


def max_all_twenty(rng):
    return {"costs": [[20] * 20 for _ in range(100)]}
