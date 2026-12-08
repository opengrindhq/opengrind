# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.


def wide_span(rng):
    # A range from near 1 to near the top limit.
    return {'low': rng.int(1, 1000), 'high': rng.int(900_000_000_000, 1_000_000_000_000)}


def top_span(rng):
    # Both ends near the top limit, with the top number itself included.
    return {'low': rng.int(999_000_000_000, 999_999_999_000), 'high': 1_000_000_000_000}


def mid_span(rng):
    # A wide range in the middle of the limits.
    low = rng.int(100_000_000_000, 400_000_000_000)
    return {'low': low, 'high': low + rng.int(400_000_000_000, 500_000_000_000)}
