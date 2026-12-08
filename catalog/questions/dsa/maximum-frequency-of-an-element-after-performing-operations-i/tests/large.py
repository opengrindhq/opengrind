"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    return {
        "nums": [rng.int(1, 100_000) for _ in range(N)],
        "k": rng.int(0, 100_000),
        "num_operations": rng.int(0, N),
    }


def all_seven(rng):
    # Every element already equal: no operation is needed and every element counts.
    return {"nums": [7] * N, "k": 0, "num_operations": 0}


def full_reach(rng):
    # k at its limit: every value can reach every other value, and every element can be moved.
    return {"nums": [rng.int(1, 100_000) for _ in range(N)], "k": 100_000, "num_operations": N}
