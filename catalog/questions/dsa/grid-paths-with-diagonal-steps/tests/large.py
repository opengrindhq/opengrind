# Generators for the large tests; each takes the harness's seeded rng and returns the arguments by name.


def random_grid(rng):
    return {'w': rng.int(900, 1000), 'h': rng.int(250, 300), 'a': rng.int(0, 899), 'b': rng.int(0, 249)}


def max_height_grid(rng):
    # The limits themselves: widest and tallest grid.
    return {'w': 1000, 'h': 300, 'a': rng.int(600, 999), 'b': rng.int(100, 299)}


def single_row_grid(rng):
    return {'w': 1000, 'h': 1, 'a': rng.int(0, 999), 'b': 0}
