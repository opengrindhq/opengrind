"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 1000


def large_random(rng):
    return {"x": [rng.int(-8000, 8000) / 8 for _ in range(N)]}


def large_ramp(rng):
    return {"x": [(i - 500) / 2 for i in range(N)]}


def large_spike(rng):
    return {"x": [1000.0] * N}
