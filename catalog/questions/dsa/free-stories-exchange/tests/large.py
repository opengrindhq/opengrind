# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def big_random(rng):
    return {'x': rng.int(2, 1000), 'y': rng.int(1, 1000), 'z': rng.int(100000000, 1000000000)}


def big_random_two(rng):
    return {'x': rng.int(100000000, 1000000000), 'y': rng.int(1, 1000000000), 'z': rng.int(1, 1000000000)}


def max_corner(rng):
    # Cheapest item and smallest bonus gap: the largest answer the limits allow.
    return {'x': 2, 'y': 1, 'z': 1000000000}
