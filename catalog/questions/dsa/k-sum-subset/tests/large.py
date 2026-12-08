# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def full_random(rng):
    return {'arr': [rng.int(0, 1_000_000_000) for _ in range(40)], 'k': rng.int(0, 1_000_000_000)}


def all_equal_max(rng):
    # Every value at the limit, so the answer is a single element at most 10^9.
    return {'arr': [1_000_000_000] * 40, 'k': 1_000_000_000}


def small_range_dupes(rng):
    # Small values repeat often, and the limit sits where many subsets come close to it.
    return {'arr': [rng.int(0, 30) for _ in range(40)], 'k': rng.int(200, 400)}
