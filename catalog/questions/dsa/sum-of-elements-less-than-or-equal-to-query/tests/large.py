"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_case(rng):
    arr = [rng.int(-10**9, 10**9) for _ in range(N)]
    queries = [rng.int(-10**9, 10**9) for _ in range(N)]
    return {"arr": arr, "queries": queries}


def rising_case(rng):
    # Values climb from -10^9 to just under 10^9, in order, so no shortcut skips the scan.
    arr = [i * 20_000 - 10**9 for i in range(N)]
    queries = [rng.int(-10**9, 10**9) for _ in range(N)]
    return {"arr": arr, "queries": queries}


def full_case(rng):
    # Every value at the limit: the largest possible answers.
    return {"arr": [10**9] * N, "queries": [10**9] * N}
