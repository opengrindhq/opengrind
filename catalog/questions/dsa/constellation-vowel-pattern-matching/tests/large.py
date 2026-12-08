"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

LETTERS = [
    ['.*.', '***', '*.*'],
    ['***', '**.', '***'],
    ['***', '.*.', '***'],
    ['***', '*.*', '***'],
    ['*.*', '*.*', '***'],
]


def _vowel(shape):
    return [[shape[r][k] for r in range(3)] for k in range(3)]


def _grid(cols):
    return {'universe': [[cols[c][r] for c in range(len(cols))] for r in range(3)]}


def max_mixed(rng):
    cols = []
    while len(cols) < 100000:
        left = 100000 - len(cols)
        if left >= 3 and rng.int(0, 2) > 0:
            cols += _vowel(LETTERS[rng.int(0, 4)])
        else:
            cols.append(['#', '#', '#'])
    return _grid(cols)


def max_tiled(rng):
    cols = []
    k = 0
    while len(cols) + 3 <= 99999:
        cols += _vowel(LETTERS[k % 5])
        k += 1
    return _grid(cols)


def random_short(rng):
    total = rng.int(3, 60)
    cols = []
    while len(cols) < total:
        left = total - len(cols)
        if left >= 3 and rng.int(0, 2) > 0:
            cols += _vowel(LETTERS[rng.int(0, 4)])
        else:
            cols.append(['#', '#', '#'])
    return _grid(cols)
