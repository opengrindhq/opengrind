"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def max_random(rng):
    return {
        "nums": [rng.int(1, 100_000) for _ in range(N)],
        "k": rng.int(1, 100_000),
    }


def max_k_one(rng):
    # With k = 1 every pair works, so the count is n * (n - 1) / 2, past the 32-bit signed limit.
    return {
        "nums": [rng.int(1, 100_000) for _ in range(N)],
        "k": 1,
    }


def max_composite_k(rng):
    # 83,160 has many divisors, so many different shared factors come up.
    return {
        "nums": [rng.int(1, 100_000) for _ in range(N)],
        "k": 83_160,
    }
