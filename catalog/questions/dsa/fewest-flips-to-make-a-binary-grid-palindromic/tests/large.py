"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_grid(rng):
    return {"grid": [[rng.int(0, 1) for _ in range(500)] for _ in range(400)]}


def one_long_row(rng):
    return {"grid": [[rng.int(0, 1) for _ in range(200000)]]}


def near_mirror(rng):
    # Two rows that mirror each other, with a few cells flipped, so the answer is small but not zero.
    row = [rng.int(0, 1) for _ in range(100000)]
    other = row[::-1]
    for _ in range(7):
        i = rng.int(0, 99999)
        other[i] = 1 - other[i]
    return {"grid": [row, other]}
