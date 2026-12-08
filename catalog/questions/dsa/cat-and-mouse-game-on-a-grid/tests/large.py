"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_board(rng):
    # 8 by 8 board, a quarter of the cells walls; the mouse, the cat and the food sit on random cells.
    picks = rng.sample(list(range(64)), 3)
    rows = []
    for r in range(8):
        line = ""
        for c in range(8):
            p = r * 8 + c
            if p == picks[0]:
                line += "M"
            elif p == picks[1]:
                line += "C"
            elif p == picks[2]:
                line += "F"
            elif rng.int(1, 100) <= 25:
                line += "#"
            else:
                line += "."
        rows.append(line)
    return {"grid": rows, "cat_jump": rng.int(1, 8), "mouse_jump": rng.int(1, 8)}


def dense_board(rng):
    # 8 by 8 board with almost half the cells walls, so paths are long and winding.
    picks = rng.sample(list(range(64)), 3)
    rows = []
    for r in range(8):
        line = ""
        for c in range(8):
            p = r * 8 + c
            if p == picks[0]:
                line += "M"
            elif p == picks[1]:
                line += "C"
            elif p == picks[2]:
                line += "F"
            elif rng.int(1, 100) <= 45:
                line += "#"
            else:
                line += "."
        rows.append(line)
    return {"grid": rows, "cat_jump": rng.int(1, 8), "mouse_jump": rng.int(1, 8)}


def open_board(rng):
    # 8 by 8 board with no walls and jumps at the top of the range.
    picks = rng.sample(list(range(64)), 3)
    rows = []
    for r in range(8):
        line = ""
        for c in range(8):
            p = r * 8 + c
            if p == picks[0]:
                line += "M"
            elif p == picks[1]:
                line += "C"
            elif p == picks[2]:
                line += "F"
            else:
                line += "."
        rows.append(line)
    return {"grid": rows, "cat_jump": rng.int(6, 8), "mouse_jump": rng.int(6, 8)}
