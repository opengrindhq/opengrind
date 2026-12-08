# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.

def random_pair(rng):
    return {'a': rng.int(-2147483648, 2147483647), 'b': rng.int(-2147483648, 2147483647)}


def lowest_pair(rng):
    # The first value is the lowest 32-bit value, so the product is far above the top limit.
    return {'a': -2147483648, 'b': rng.int(-2147483648, -2147483000)}


def near_root(rng):
    # Values whose product is close to the lowest 32-bit value, almost always still inside the range.
    return {'a': rng.int(-46341, -46000), 'b': rng.int(46000, 46341)}
