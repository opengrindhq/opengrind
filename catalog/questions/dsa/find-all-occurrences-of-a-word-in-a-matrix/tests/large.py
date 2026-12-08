# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

def random_grid(rng):
    letters = 'ABC'
    matrix = [[letters[rng.int(0, 2)] for _ in range(20)] for _ in range(20)]
    word = ''.join(letters[rng.int(0, 2)] for _ in range(5))
    return {'matrix': matrix, 'word': word}


def abcd_grid(rng):
    # Four letters, so only a few neighbours match each step; the longest word the limits allow.
    letters = 'ABCD'
    matrix = [[letters[rng.int(0, 3)] for _ in range(20)] for _ in range(20)]
    return {'matrix': matrix, 'word': 'ABCDABCD'}


def all_a_grid(rng):
    # One letter everywhere: every cell is a start, and every neighbour matches.
    return {'matrix': [['A'] * 20 for _ in range(20)], 'word': 'AAA'}
