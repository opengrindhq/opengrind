"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_values(rng):
    # A random bound up to 10^6, values spread across the whole range, and a goal anywhere in its range.
    bound = rng.int(1, 1_000_000)
    return {
        "nums": [rng.int(-bound, bound) for _ in range(N)],
        "limit": bound,
        "goal": rng.int(-1_000_000_000, 1_000_000_000),
    }


def all_at_limit(rng):
    # Every value at the bound: the sum reaches 10^11, far past 32 bits.
    return {"nums": [1_000_000] * N, "limit": 1_000_000, "goal": -1_000_000_000}


def all_at_minus_limit(rng):
    # Every value at minus the bound, with a goal that leaves a gap that is not a multiple of the bound.
    return {"nums": [-1_000_000] * N, "limit": 1_000_000, "goal": -999_999_000}
