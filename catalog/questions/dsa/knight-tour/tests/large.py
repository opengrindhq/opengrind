# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.


def eight_square(rng):
    return {'n': 8, 'm': 8}


def eight_by_seven(rng):
    return {'n': 8, 'm': 7}


def random_board(rng):
    # Seven rows, five or six columns: a random board near the limits.
    return {'n': 7, 'm': rng.int(5, 6)}
