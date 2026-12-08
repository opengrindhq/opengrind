"""Generators for the random tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LINES = ((0, 1, 2), (3, 4, 5), (6, 7, 8), (0, 3, 6), (1, 4, 7), (2, 5, 8), (0, 4, 8), (2, 4, 6))


def random_game(rng):
    # Play a random game: shuffle the squares, then place marks in turn, stopping early on a win.
    order = list(range(9))
    rng.shuffle(order)
    cells = [" "] * 9
    for turn in range(rng.int(1, 9)):
        mark = "X" if turn % 2 == 0 else "O"
        cells[order[turn]] = mark
        if any(all(cells[i] == mark for i in line) for line in LINES):
            break
    return {"board": ["".join(cells[r * 3:r * 3 + 3]) for r in range(3)]}


def random_noise(rng):
    # Scatter the marks at random. Most boards like this cannot come from a legal game.
    cells = [" XO"[rng.int(0, 2)] for _ in range(9)]
    return {"board": ["".join(cells[r * 3:r * 3 + 3]) for r in range(3)]}
