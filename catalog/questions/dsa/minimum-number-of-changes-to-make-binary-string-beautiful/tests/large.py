"""Generators for large tests. Each takes the harness's seeded `rng` and returns arguments by name."""


def max_alternating(rng):
    return {"s": "01" * 50_000}


def max_all_ones(rng):
    return {"s": "1" * 100_000}


def max_random(rng):
    chars = ["0", "1"]
    return {"s": "".join(chars[rng.int(0, 1)] for _ in range(100_000))}
