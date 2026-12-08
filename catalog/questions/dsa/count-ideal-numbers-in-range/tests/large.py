# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def wide_random(rng):
    low = rng.int(1, 1_000_000_000)
    high = rng.int(low, 1_000_000_000)
    return {'low': low, 'high': high}


def max_range(rng):
    return {'low': rng.int(1, 100), 'high': rng.int(999_999_000, 1_000_000_000)}


def top_window(rng):
    return {'low': rng.int(100_000_000, 400_000_000), 'high': rng.int(900_000_000, 1_000_000_000)}
