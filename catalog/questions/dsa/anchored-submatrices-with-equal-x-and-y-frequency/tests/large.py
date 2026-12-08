"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_grid(rng):
    # Each cell is X, Y or a dot with equal odds, so balanced submatrices turn up all over the grid.
    return {"grid": [["XY."[rng.int(0, 2)] for _ in range(N)] for _ in range(N)]}


def checkerboard(rng):
    # X and Y alternate like a checkerboard, so a submatrix balances whenever its area is even.
    return {"grid": [["X" if (r + c) % 2 == 0 else "Y" for c in range(N)] for r in range(N)]}


def all_dots(rng):
    # Nothing but dots: every submatrix balances at zero, and none holds an X.
    return {"grid": [["." for _ in range(N)] for _ in range(N)]}
