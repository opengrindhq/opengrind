"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ROWS = 500
COLS = 400


def random_crate(rng):
    return {"box_grid": [[".#*"[rng.int(0, 2)] for _ in range(COLS)] for _ in range(ROWS)]}


def all_stones(rng):
    return {"box_grid": [["#"] * COLS for _ in range(ROWS)]}


def sparse_crate(rng):
    # Obstacles are rare and stones are common, so each stone slides far along its row before it lands.
    def cell(roll):
        if roll == 0:
            return "*"
        return "#" if roll < 60 else "."
    return {"box_grid": [[cell(rng.int(0, 199)) for _ in range(COLS)] for _ in range(ROWS)]}
