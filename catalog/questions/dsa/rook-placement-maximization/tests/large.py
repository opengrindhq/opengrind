# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def empty_board(rng):
    return {'n': N, 'rooks': []}


def random_rooks(rng):
    rows = rng.sample(list(range(N)), 60_000)
    cols = rng.sample(list(range(N)), 60_000)
    return {'n': N, 'rooks': [[r, c] for r, c in zip(rows, cols)]}


def nearly_full(rng):
    # Every row but one and every column but one hold a rook, so exactly one new rook fits.
    rows = [i for i in range(N) if i != 40_000]
    cols = [i for i in range(N) if i != 71_123]
    rng.shuffle(cols)
    return {'n': N, 'rooks': [[r, c] for r, c in zip(rows, cols)]}
