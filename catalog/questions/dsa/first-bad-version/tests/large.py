"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

TOP = 2**31 - 1


def large_random_first(rng):
    # A very large range with the first bad version somewhere in the middle of it.
    n = rng.int(1_000_000_000, TOP)
    return {"n": n, "bad": rng.int(1, n)}


def large_near_top(rng):
    # The full range, with the first bad version close to the top.
    return {"n": TOP, "bad": rng.int(TOP - 1000, TOP)}
