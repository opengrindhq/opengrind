# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.


def random_wide(rng):
    # A wide range that starts low and ends near the top of the limit.
    return {'low': rng.int(1, 100_000_000), 'high': rng.int(900_000_000, 1_000_000_000), 'digit': rng.int(0, 9), 'times': rng.int(0, 9)}


def full_span(rng):
    # The whole limit range. Only 1000000000 has nine zeros, so the answer is small.
    return {'low': 1, 'high': 1_000_000_000, 'digit': 0, 'times': 9}


def impossible_times(rng):
    # Eighteen copies of a digit cannot fit in a number of at most ten digits, so the answer is zero.
    return {'low': rng.int(1, 1000), 'high': 1_000_000_000, 'digit': 4, 'times': 18}


def full_range_ones(rng):
    # Every number from 1 to the limit that has exactly one 1 digit.
    return {'low': 1, 'high': 1_000_000_000, 'digit': 1, 'times': 1}
