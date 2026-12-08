"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def large_max_sum_small_n(rng):
    return {"n": 2, "index": 0, "max_sum": 1_000_000_000}


def large_max_sum_moderate_n(rng):
    return {"n": 10, "index": 5, "max_sum": 1_000_000_000}


def large_n_equals_max_sum(rng):
    return {"n": 1_000_000_000, "index": 123_456_789, "max_sum": 1_000_000_000}
