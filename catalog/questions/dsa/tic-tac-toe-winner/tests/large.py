# Generators for the random boards. Each returns the board argument; expected answers are computed by the build.


def full_board(rng):
    lines = [(0, 1, 2), (3, 4, 5), (6, 7, 8), (0, 3, 6), (1, 4, 7), (2, 5, 8), (0, 4, 8), (2, 4, 6)]
    while True:
        cells = ['X'] * 4 + ['O'] * 4 + ['_']
        rng.shuffle(cells)
        won = False
        for a, b, c in lines:
            if cells[a] != '_' and cells[a] == cells[b] == cells[c]:
                won = True
        if not won:
            return {'board': [''.join(cells[0:3]), ''.join(cells[3:6]), ''.join(cells[6:9])]}


def mid_board(rng):
    lines = [(0, 1, 2), (3, 4, 5), (6, 7, 8), (0, 3, 6), (1, 4, 7), (2, 5, 8), (0, 4, 8), (2, 4, 6)]
    while True:
        cells = ['X'] * 3 + ['O'] * 3 + ['_'] * 3
        rng.shuffle(cells)
        won = False
        for a, b, c in lines:
            if cells[a] != '_' and cells[a] == cells[b] == cells[c]:
                won = True
        if not won:
            return {'board': [''.join(cells[0:3]), ''.join(cells[3:6]), ''.join(cells[6:9])]}


def sparse_board(rng):
    lines = [(0, 1, 2), (3, 4, 5), (6, 7, 8), (0, 3, 6), (1, 4, 7), (2, 5, 8), (0, 4, 8), (2, 4, 6)]
    while True:
        cells = ['X'] * 2 + ['O'] * 2 + ['_'] * 5
        rng.shuffle(cells)
        won = False
        for a, b, c in lines:
            if cells[a] != '_' and cells[a] == cells[b] == cells[c]:
                won = True
        if not won:
            return {'board': [''.join(cells[0:3]), ''.join(cells[3:6]), ''.join(cells[6:9])]}
