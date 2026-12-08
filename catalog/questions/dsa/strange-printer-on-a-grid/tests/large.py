"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def layered_60(rng):
    # Colour 1 covers the whole grid, then 59 random rectangles are painted one colour each, in order.
    grid = [[1] * 60 for _ in range(60)]
    for colour in range(2, 61):
        top = rng.int(0, 59)
        bottom = rng.int(top, 59)
        left = rng.int(0, 59)
        right = rng.int(left, 59)
        for r in range(top, bottom + 1):
            for c in range(left, right + 1):
                grid[r][c] = colour
    return {"target_grid": grid}


def random_60(rng):
    # Random colours everywhere: almost never printable, and the search has to find a cycle.
    return {"target_grid": [[rng.int(1, 60) for _ in range(60)] for _ in range(60)]}


def flat_60(rng):
    # The largest grid with one colour: every rectangle is the whole grid.
    return {"target_grid": [[60] * 60 for _ in range(60)]}
