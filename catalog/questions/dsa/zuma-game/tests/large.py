"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

COLORS = "RYBGW"


def random_row(rng, length):
    row = []
    while len(row) < length:
        c = COLORS[rng.int(0, 4)]
        if len(row) >= 2 and row[-1] == c and row[-2] == c:
            continue
        row.append(c)
    return "".join(row)


def random_max(rng):
    hand = "".join(COLORS[rng.int(0, 4)] for _ in range(5))
    return {"board": random_row(rng, 16), "hand": hand}


def paired_max(rng):
    row = []
    while len(row) < 16:
        c = COLORS[rng.int(0, 4)]
        if row and row[-1] == c:
            continue
        row += [c, c]
    hand = "".join(COLORS[rng.int(0, 2)] for _ in range(5))
    return {"board": "".join(row), "hand": hand}
