"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_big(rng):
    return {"n": rng.int(0, 100_000)}


def max_n(rng):
    # The largest allowed n. No number reaches it, so the answer is -1.
    return {"n": 100_000}
