"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ROWS = 500
COLS = 500


def full_grid(rng):
    # Every cell is the same letter: a loop is everywhere, and the first search finds one at once.
    return {"grid": [["a"] * COLS for _ in range(ROWS)]}


def snake(rng):
    # Even rows are solid lines of "a", joined to the next line by one "a" at alternating ends of an odd row.
    # The "a" cells form one long path with no loop, and the "b" cells in odd rows are separate short lines.
    grid = []
    for r in range(ROWS):
        if r % 2 == 0:
            grid.append(["a"] * COLS)
        else:
            joint = COLS - 1 if (r // 2) % 2 == 0 else 0
            grid.append(["a" if c == joint else "b" for c in range(COLS)])
    return {"grid": grid}


def random_two_letters(rng):
    # Only a and b at random: small same-letter pieces are everywhere, and loops appear in many places.
    return {"grid": [["ab"[rng.int(0, 1)] for _ in range(COLS)] for _ in range(ROWS)]}
