# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

def random_pair(rng):
    return {'x': rng.int(1, 1000000000), 'y': rng.int(1, 1000000000)}

def near_max_tie(rng):
    # Both piles near the limit, so many pairs are ties or one candy apart.
    return {'x': rng.int(999999990, 1000000000), 'y': rng.int(999999990, 1000000000)}

def extremes(rng):
    # One pile near the limit against a pile anywhere in range.
    return {'x': rng.int(999000000, 1000000000), 'y': rng.int(1, 1000000000)}
