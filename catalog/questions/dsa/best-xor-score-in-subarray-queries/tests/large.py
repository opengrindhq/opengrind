"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 2000
Q = 100_000
TOP = 2**31 - 1


def random_row(rng):
    nums = [rng.int(0, TOP) for _ in range(N)]
    queries = [[lo, rng.int(lo, N - 1)] for lo in (rng.int(0, N - 1) for _ in range(Q))]
    return {"nums": nums, "queries": queries}


def small_values(rng):
    nums = [rng.int(0, 7) for _ in range(N)]
    queries = [[lo, rng.int(lo, N - 1)] for lo in (rng.int(0, N - 1) for _ in range(Q))]
    return {"nums": nums, "queries": queries}


def limit_values(rng):
    # Almost every value at the top of the allowed range, with a few zeros to break up the pattern.
    nums = [0 if rng.int(0, 9) == 0 else TOP for _ in range(N)]
    queries = [[lo, rng.int(lo, N - 1)] for lo in (rng.int(0, N - 1) for _ in range(Q))]
    return {"nums": nums, "queries": queries}
