# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.
LIMIT = 10 ** 12

def random_range(rng):
    l = rng.int(1, LIMIT)
    r = rng.int(l, LIMIT)
    return {'l': l, 'r': r}

def wide_range(rng):
    # Starts at 1 and stops just short of the limit, so the answer is large.
    return {'l': 1, 'r': LIMIT - rng.int(1, 1000)}

def tail_range(rng):
    # Starts somewhere in the top part of the range and ends at a fixed value.
    return {'l': rng.int(LIMIT // 10, LIMIT - 10 ** 6), 'r': LIMIT - 7}
