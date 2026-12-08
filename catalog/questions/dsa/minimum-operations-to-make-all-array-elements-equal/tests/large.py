"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def max_random(rng):
    return {
        "nums": [rng.int(1, 1_000_000_000) for _ in range(N)],
        "queries": [rng.int(1, 1_000_000_000) for _ in range(N)],
    }


def max_same_values(rng):
    # Every number at the top of the range, so each target pays nearly 10^9 per number.
    return {
        "nums": [1_000_000_000] * N,
        "queries": [rng.int(1, 1_000_000_000) for _ in range(N)],
    }


def max_spread(rng):
    # Values climb in steps of 10,000 across the whole range, with random targets.
    return {
        "nums": [1 + i * 10_000 for i in range(N)],
        "queries": [rng.int(1, 1_000_000_000) for _ in range(N)],
    }
