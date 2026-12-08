'''Generators for the board tests. Each takes the harness's seeded rng and returns the arguments by name.'''


def board_from(cells):
    return [cells[r * 8:(r + 1) * 8] for r in range(8)]


def decode(cells):
    value = 0
    for i in range(64):
        if cells[i]:
            value ^= i
    return value


def empty_zero(rng):
    return {'board': board_from([0] * 64), 'secret': 0}


def full_zero(rng):
    return {'board': board_from([1] * 64), 'secret': 0}


def full_17(rng):
    return {'board': board_from([1] * 64), 'secret': 17}


def empty_63(rng):
    return {'board': board_from([0] * 64), 'secret': 63}


def cell0_secret1(rng):
    cells = [0] * 64
    cells[0] = 1
    return {'board': board_from(cells), 'secret': 1}


def cell63_secret0(rng):
    cells = [0] * 64
    cells[63] = 1
    return {'board': board_from(cells), 'secret': 0}


def corner_already(rng):
    cells = [0] * 64
    cells[0] = 1
    return {'board': board_from(cells), 'secret': 0}


def checkerboard(rng):
    cells = [1 if (i // 8 + i % 8) % 2 == 0 else 0 for i in range(64)]
    return {'board': board_from(cells), 'secret': 0}


def stripes(rng):
    cells = [1 if (i // 8) % 2 == 1 else 0 for i in range(64)]
    return {'board': board_from(cells), 'secret': 5}


def corners_63(rng):
    cells = [0] * 64
    cells[0] = 1
    cells[63] = 1
    return {'board': board_from(cells), 'secret': 63}


def checker_already(rng):
    # Inverted checkerboard: a different board from checkerboard, still needing no flip.
    cells = [1 if (i // 8 + i % 8) % 2 == 1 else 0 for i in range(64)]
    return {'board': board_from(cells), 'secret': decode(cells)}


def random_a(rng):
    cells = [rng.int(0, 1) for _ in range(64)]
    return {'board': board_from(cells), 'secret': rng.int(0, 63)}


def random_b(rng):
    cells = [rng.int(0, 1) for _ in range(64)]
    return {'board': board_from(cells), 'secret': rng.int(0, 63)}


def random_already(rng):
    cells = [rng.int(0, 1) for _ in range(64)]
    return {'board': board_from(cells), 'secret': decode(cells)}
