"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ROWS = 100
WIDTH = 100


def letter(rng):
    return chr(97 + rng.int(0, 25))


def random_grid(rng):
    return {"strs": ["".join(letter(rng) for _ in range(WIDTH)) for _ in range(ROWS)]}


def nearly_sorted(rng):
    # Every row starts from the same sorted word, with two letters changed at random places.
    base = [letter(rng) for _ in range(WIDTH)]
    base.sort()
    rows = []
    for _ in range(ROWS):
        row = list(base)
        for _ in range(2):
            row[rng.int(0, WIDTH - 1)] = letter(rng)
        rows.append("".join(row))
    return {"strs": rows}


def all_z(rng):
    return {"strs": ["z" * WIDTH for _ in range(ROWS)]}
