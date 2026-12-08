"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

M = 20


def _grid(rng, wall_percent):
    rows = [["#" if rng.int(1, 100) <= wall_percent else "." for _ in range(M)] for _ in range(M)]
    cells = [(r, c) for r in range(M) for c in range(M)]
    spots = rng.sample(cells, 3)
    for symbol, (r, c) in zip("SBT", spots):
        rows[r][c] = symbol
    return {"grid": rows}


def open_field(rng):
    return _grid(rng, 0)


def quarter_walls(rng):
    return _grid(rng, 25)


def dense_walls(rng):
    return _grid(rng, 40)
