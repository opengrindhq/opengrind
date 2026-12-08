# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_row(rng):
    return {"arr": [rng.int(-10_000, 10_000) for _ in range(N)]}


def rising_row(rng):
    # Non-decreasing: every five positions share a value, from -10,000 up to 9,999.
    return {"arr": [i // 5 - 10_000 for i in range(N)]}


def full_row(rng):
    # Every value at the top limit, so nothing is ever smaller than its neighbours.
    return {"arr": [10_000] * N}
