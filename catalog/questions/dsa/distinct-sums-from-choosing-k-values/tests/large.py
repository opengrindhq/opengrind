# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def random_mix(rng):
    return {'a': rng.int(0, 100000), 'b': rng.int(0, 100000), 'k': 5000}


def random_pair(rng):
    return {'a': rng.int(0, 100000), 'b': rng.int(0, 100000), 'k': rng.int(4000, 5000)}


def top_gap(rng):
    # Two values one apart at the top of the range, with the largest count.
    return {'a': 100000, 'b': 99999, 'k': 5000}


def all_a_max_gap(rng):
    # Only A-heavy choices spread far apart: every total is a multiple of 100000.
    return {'a': 100000, 'b': 0, 'k': 5000}


def all_b_max_gap(rng):
    # The mirror of all_a_max_gap: the large value is B.
    return {'a': 0, 'b': 100000, 'k': 5000}


def dense_small_sums(rng):
    # Small values with the largest count: about 5,000 totals packed close together.
    return {'a': 3, 'b': 4, 'k': 5000}
