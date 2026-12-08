# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def big_random(rng):
    # Sorted random values across the full range, with a random target.
    arr = sorted(rng.int(-1_000_000, 1_000_000) for _ in range(N))
    return {'arr': arr, 'x': rng.int(-2_000_000, 2_000_000)}


def rising_row(rng):
    # Evenly rising values; every pair with index sum 100000 sums to exactly 0, so many pairs tie.
    arr = [i * 20 - 1_000_000 for i in range(N)]
    return {'arr': arr, 'x': 0}


def full_row(rng):
    # Every value at the top of the range, with the target at the largest possible sum.
    return {'arr': [1_000_000] * N, 'x': 2_000_000}
