"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def random_city(rng):
    grid = []
    for _ in range(50):
        row = []
        for _ in range(50):
            x = rng.int(0, 99)
            row.append(1 if x < 20 else 2 if x < 35 else 0)
        grid.append(row)
    grid[0][0] = 1
    return {"grid": grid}


def open_field(rng):
    grid = [[0] * 50 for _ in range(50)]
    for _ in range(6):
        grid[rng.int(0, 49)][rng.int(0, 49)] = 1
    return {"grid": grid}


def maze(rng):
    grid = [[0] * 50 for _ in range(50)]
    for r in range(2, 50, 4):
        gap = rng.int(0, 49)
        for c in range(50):
            if c != gap:
                grid[r][c] = 2
    for _ in range(8):
        grid[rng.int(0, 49)][rng.int(0, 49)] = 1
    return {"grid": grid}
