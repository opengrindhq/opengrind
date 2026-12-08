"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def large_odd(rng):
    # An odd number anywhere up to 10^10 - 1: no split exists, so the answer is empty.
    return {"final_sum": 2 * rng.int(0, 4_999_999_999) + 1}


def large_even(rng):
    # An even number up to about 2.2 million: a split with about fifteen hundred parts.
    return {"final_sum": 2 * rng.int(1, 1_100_000)}
