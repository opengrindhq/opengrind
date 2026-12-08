"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_range(rng):
    a = rng.int(1, 1_000_000_000)
    b = rng.int(1, 1_000_000_000)
    return {"low": min(a, b), "high": max(a, b)}


def wide_range(rng):
    return {"low": rng.int(1, 1000), "high": 1_000_000_000 - rng.int(0, 1000)}


def top_range(rng):
    return {"low": rng.int(999_000_000, 999_999_999), "high": 1_000_000_000}
