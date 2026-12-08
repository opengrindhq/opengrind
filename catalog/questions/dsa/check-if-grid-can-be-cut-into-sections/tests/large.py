"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10**9
COUNT = 100_000
COLS = 317
CELL = 3_000_000


def lattice(rng):
    # 100,000 blocks, one per cell of a grid of 317 columns, each block placed inside its own cell so none overlap.
    blocks = []
    for i in range(COUNT):
        x0, y0 = (i % COLS) * CELL, (i // COLS) * CELL
        x1 = x0 + rng.int(0, 1_000_000)
        x2 = x0 + rng.int(1_000_001, 2_999_999)
        y1 = y0 + rng.int(0, 1_000_000)
        y2 = y0 + rng.int(1_000_001, 2_999_999)
        blocks.append([x1, y1, x2, y2])
    return {"n": N, "rectangles": blocks}


def staggered(rng):
    # Blocks stacked upward, each one overlapping the next in height, alternating between a left and a right
    # half of the board. Neighbours never share a column, so the blocks never overlap.
    step = 9_999
    blocks = []
    for i in range(COUNT):
        if i % 2 == 0:
            x1, x2 = 0, 400_000_000
        else:
            x1, x2 = 500_000_000, 900_000_000
        blocks.append([x1, i * step, x2, (i + 1) * step + 1])
    # Shuffle the stacking order so the blocks come in no particular order.
    rng.shuffle(blocks)
    return {"n": N, "rectangles": blocks}
