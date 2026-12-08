"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {
        "nums": [rng.int(1, 1_000_000_000) for _ in range(N)],
        "max_operations": rng.int(1, 1_000_000_000),
    }


def random_small(rng):
    # Small bags, many of them equal, with a budget in the same small range.
    return {
        "nums": [rng.int(1, 1000) for _ in range(N)],
        "max_operations": rng.int(1, 1000),
    }


def full_bags(rng):
    # Every bag at the limit and the largest budget allowed.
    return {"nums": [1_000_000_000] * N, "max_operations": 1_000_000_000}
