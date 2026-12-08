"""Generators for large tests."""

N = 100_000


def large_random(rng):
    return {
        "n": N,
        "speed": [rng.int(1, 100_000) for _ in range(N)],
        "efficiency": [rng.int(1, 100_000_000) for _ in range(N)],
        "k": 50_000,
    }


def large_increasing(rng):
    return {
        "n": N,
        "speed": [1 + (i * 99_999) // N for i in range(N)],
        "efficiency": [1 + (i * 99_999_999) // N for i in range(N)],
        "k": 50_000,
    }


def large_max_values(rng):
    return {
        "n": N,
        "speed": [100_000] * N,
        "efficiency": [100_000_000] * N,
        "k": N,
    }
