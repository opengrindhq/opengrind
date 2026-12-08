"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIZE = 500


def random_grid(rng):
    return {"grid": [["WE0"[rng.int(0, 2)] for _ in range(SIZE)] for _ in range(SIZE)]}


def open_field(rng):
    # Mostly empty cells with long open lines, so every bomb scans far in each direction.
    return {"grid": [["E" if (r * SIZE + c) % 7 == 0 else "0" for c in range(SIZE)] for r in range(SIZE)]}


def sparse_grid(rng):
    return {"grid": [["E" if rng.int(0, 19) == 0 else ("W" if rng.int(0, 49) == 0 else "0") for _ in range(SIZE)]
                     for _ in range(SIZE)]}
