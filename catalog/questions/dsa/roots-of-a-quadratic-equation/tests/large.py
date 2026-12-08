# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def big_mixed(rng):
    # Large positive a with negative b and c: the discriminant is large and the roots have fractions.
    return {'a': rng.int(900, 1000), 'b': rng.int(-1000, -900), 'c': rng.int(-1000, -900)}


def big_flipped(rng):
    # Large negative a with positive b and c: mirror image of big_mixed.
    return {'a': rng.int(-1000, -900), 'b': rng.int(900, 1000), 'c': rng.int(900, 1000)}
