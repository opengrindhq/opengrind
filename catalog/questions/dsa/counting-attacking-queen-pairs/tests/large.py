N = 100_000


def random_board(rng):
    n = 1_000_000
    seen = set()
    rows = []
    cols = []
    while len(rows) < N:
        r = rng.int(1, n)
        c = rng.int(1, n)
        if (r, c) in seen:
            continue
        seen.add((r, c))
        rows.append(r)
        cols.append(c)
    return {'n': n, 'rows': rows, 'cols': cols}


def dense_board(rng):
    # A 1000 by 1000 board with 10 percent of its squares occupied, so many pairs attack.
    n = 1000
    seen = set()
    rows = []
    cols = []
    while len(rows) < N:
        r = rng.int(1, n)
        c = rng.int(1, n)
        if (r, c) in seen:
            continue
        seen.add((r, c))
        rows.append(r)
        cols.append(c)
    return {'n': n, 'rows': rows, 'cols': cols}


def one_row(rng):
    # Every queen in row 1: the answer is the number of pairs, about 5 billion, so the modulo matters.
    return {'n': N, 'rows': [1] * N, 'cols': [c for c in range(1, N + 1)]}


def anti_diagonal_full(rng):
    # Every queen on one anti-diagonal.
    return {'n': N, 'rows': [r for r in range(1, N + 1)], 'cols': [N + 1 - r for r in range(1, N + 1)]}
