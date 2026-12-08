"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 100_000


def random_row(rng):
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)], "lo": 0, "hi": N - 1}


def zigzag_row(rng):
    return {"nums": [-10_000 if i % 2 == 0 else 10_000 for i in range(N)], "lo": 1, "hi": N - 2}


def offset_row(rng):
    return {"nums": [rng.int(-10_000, 10_000) for _ in range(N)], "lo": 17, "hi": N - 10}
