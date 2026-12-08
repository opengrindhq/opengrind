"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ROWS = 200
COLUMNS = 200


def random_grid(rng):
    return {"dungeon": [[rng.int(-1000, 1000) for _ in range(COLUMNS)] for _ in range(ROWS)]}


def all_monsters(rng):
    return {"dungeon": [[rng.int(-1000, -1) for _ in range(COLUMNS)] for _ in range(ROWS)]}


def extremes(rng):
    # Every room is at one of the two limits: a monster of 1,000 or a potion of 1,000.
    return {"dungeon": [[1000 if rng.int(0, 1) else -1000 for _ in range(COLUMNS)] for _ in range(ROWS)]}
