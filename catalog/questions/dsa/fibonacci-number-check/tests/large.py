"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def near_limit(rng):
    # Just under the limit, above the largest Fibonacci number within it.
    return {"n": rng.int(9001, 9998)}


def mid_range(rng):
    # Between 2584 and 4181 there are no Fibonacci numbers, so every answer here is false.
    return {"n": rng.int(2600, 2999)}
