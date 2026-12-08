"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_grid(rng):
    matrix = [[rng.int(0, 9) for _ in range(50)] for _ in range(50)]
    pattern = []
    for _ in range(3):
        row = ''
        for _ in range(3):
            if rng.int(0, 1) == 0:
                row += str(rng.int(0, 9))
            else:
                row += chr(97 + rng.int(0, 2))
        pattern.append(row)
    return {'matrix': matrix, 'pattern': pattern}


def no_match_block(rng):
    # All zeros, and the pattern asks for a 2 in its last cell: no block can match.
    matrix = [[0] * 50 for _ in range(50)]
    pattern = ['a' * 25 for _ in range(24)]
    pattern.append('a' * 24 + '2')
    return {'matrix': matrix, 'pattern': pattern}


def full_block(rng):
    # Every cell at 9 and a full-size pattern of one letter: the answer is the first corner.
    matrix = [[9] * 50 for _ in range(50)]
    pattern = ['a' * 50 for _ in range(50)]
    return {'matrix': matrix, 'pattern': pattern}
