"""Generators for the random tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.

The board has six cells, so there is no size to push to a limit: these only shuffle the tiles."""


def random_board(rng):
    cells = [0, 1, 2, 3, 4, 5]
    rng.shuffle(cells)
    return {"board": [cells[0:3], cells[3:6]]}
