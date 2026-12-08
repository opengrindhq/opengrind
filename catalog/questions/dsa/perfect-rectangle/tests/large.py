"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

COLS, ROWS = 100, 200            # 20,000 cells
WIDTH, HEIGHT = 2_000, 1_000     # the cells fill the whole range from -100,000 to 100,000


def _cells():
    out = []
    for c in range(COLS):
        for r in range(ROWS):
            x = -100_000 + c * WIDTH
            y = -100_000 + r * HEIGHT
            out.append([x, y, x + WIDTH, y + HEIGHT])
    return out


def big_tiling(rng):
    # Every cell of the full range, in a random order: an exact fill.
    pieces = _cells()
    rng.shuffle(pieces)
    return {"rectangles": pieces}


def big_gap(rng):
    # The same grid with one cell left out: a gap that the areas reveal.
    pieces = _cells()
    del pieces[rng.int(0, len(pieces) - 1)]
    rng.shuffle(pieces)
    return {"rectangles": pieces}


def big_swap(rng):
    # One cell is left out and another is added twice: the total area still matches, but the fill is wrong.
    pieces = _cells()
    gone = rng.int(0, len(pieces) - 1)
    twice = rng.int(0, len(pieces) - 1)
    while twice == gone:
        twice = rng.int(0, len(pieces) - 1)
    pieces.append(list(pieces[twice]))
    del pieces[gone]
    rng.shuffle(pieces)
    return {"rectangles": pieces}
