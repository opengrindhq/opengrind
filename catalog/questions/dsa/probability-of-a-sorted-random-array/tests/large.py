# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.

def random_case(rng):
    count = rng.int(1, 10)
    return {'n_values': [rng.int(2, 1000) for _ in range(count)], 'm_values': [rng.int(2, 1000) for _ in range(count)]}


def edge_mix(rng):
    # Sizes near the limit, with M at both extremes and the smallest allowed M.
    return {'n_values': [1000, 999, 998, 997, 996, 995, 994, 993, 992, 991], 'm_values': [1000, 1000, 999, 2, 1000, 500, 1000, 3, 1000, 1000]}


def full_range(rng):
    # Every case at the limits: the largest work and the largest intermediate products.
    return {'n_values': [1000] * 10, 'm_values': [1000] * 10}
