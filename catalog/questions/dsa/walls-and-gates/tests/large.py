"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

R = 250
EMPTY = 2147483647


def random_field(rng):
    # About one cell in ten is a gate, three in ten walls, the rest empty: many rooms are cut off.
    rows = []
    for _ in range(R):
        row = []
        for _ in range(R):
            roll = rng.int(0, 9)
            row.append(0 if roll == 0 else (-1 if roll < 3 else EMPTY))
        rows.append(row)
    return {"rooms": rows}


def one_gate_corner(rng):
    # An open room with a single gate in one corner: every distance is set by a long walk.
    rows = [[EMPTY] * R for _ in range(R)]
    rows[0][0] = 0
    return {"rooms": rows}


def ladder(rng):
    # Open corridors on the even rows, walls on the odd rows with one door that alternates left and right.
    rows = []
    for r in range(R):
        if r % 2 == 0:
            rows.append([EMPTY] * R)
        else:
            door = 0 if (r // 2) % 2 == 0 else R - 1
            rows.append([EMPTY if c == door else -1 for c in range(R)])
    rows[0][0] = 0
    return {"rooms": rows}
