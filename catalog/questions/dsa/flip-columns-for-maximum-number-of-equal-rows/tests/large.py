"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

M = 300
N = 300


def random_grid(rng):
    # Every cell is 0 or 1 at random.
    return {"matrix": [[rng.int(0, 1) for _ in range(N)] for _ in range(M)]}


def pattern_grid(rng):
    # Four base rows; each grid row is one of them, flipped at random, so many rows share a label.
    base = [[rng.int(0, 1) for _ in range(N)] for _ in range(4)]
    rows = []
    for _ in range(M):
        row = list(base[rng.int(0, 3)])
        if rng.int(0, 1):
            row = [1 - x for x in row]
        rows.append(row)
    return {"matrix": rows}


def all_zero_grid(rng):
    # Every cell is 0, so every row is constant with no flips at all.
    return {"matrix": [[0] * N for _ in range(M)]}
