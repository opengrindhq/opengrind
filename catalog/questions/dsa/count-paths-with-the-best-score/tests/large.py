"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def _board(rng, n, wall_percent, ones=False):
    # E sits in the top left, S in the bottom right; other cells are walls, digits, or all ones.
    rows = []
    for r in range(n):
        cells = []
        for c in range(n):
            if r == 0 and c == 0:
                cells.append("E")
            elif r == n - 1 and c == n - 1:
                cells.append("S")
            elif ones:
                cells.append("1")
            elif rng.int(1, 100) <= wall_percent:
                cells.append("X")
            else:
                cells.append(str(rng.int(1, 9)))
        rows.append("".join(cells))
    return rows


def small_board(rng):
    return {"board": _board(rng, rng.int(2, 6), 20)}


def random_board(rng):
    return {"board": _board(rng, N, 15)}


def ones_board(rng):
    return {"board": _board(rng, N, 0, ones=True)}


def sparse_board(rng):
    return {"board": _board(rng, N, 3)}
