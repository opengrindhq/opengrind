def random_triple(rng):
    return {'a': rng.int(-1000000000, 1000000000), 'b': rng.int(-1000000000, 1000000000), 'c': rng.int(-1000000000, 1000000000)}


def extreme_triple(rng):
    # Two numbers at opposite limits, one anywhere in range.
    return {'a': rng.int(999999000, 1000000000), 'b': rng.int(-1000000000, -999999000), 'c': rng.int(-1000000000, 1000000000)}
