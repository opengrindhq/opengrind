"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_spread(rng):
    # Values spread over the whole range, with a random k and a random number of operations.
    return {
        "nums": [rng.int(1, 1_000_000_000) for _ in range(N)],
        "k": rng.int(0, 1_000_000_000),
        "num_operations": rng.int(0, N),
    }


def clustered(rng):
    # Values from a small range, so many elements share each value and the windows hold many copies.
    return {
        "nums": [rng.int(1, 2_000) for _ in range(N)],
        "k": rng.int(0, 40),
        "num_operations": rng.int(0, N // 2),
    }


def near_limit(rng):
    # Values near the top of the range, with k as large as allowed: window edges go past 10^9.
    return {
        "nums": [rng.int(999_000_000, 1_000_000_000) for _ in range(N)],
        "k": rng.int(900_000_000, 1_000_000_000),
        "num_operations": rng.int(0, 5_000),
    }
