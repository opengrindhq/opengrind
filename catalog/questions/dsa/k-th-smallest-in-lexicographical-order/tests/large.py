"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

MAX_N = 10**9


def random_huge(rng):
    # k in the last three quarters of the order, so the walk has to take hundreds of millions of steps.
    n = rng.int(10**8, MAX_N)
    return {"n": n, "k": rng.int(n // 4, n)}


def deep_huge(rng):
    # The largest n, with k in the last ninety percent of the order, so the answer lies deep in the walk.
    return {"n": MAX_N, "k": rng.int(10**8, MAX_N)}
