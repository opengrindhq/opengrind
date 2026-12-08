# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

ROWS = 2000
COLS = 50


def random_grid(rng):
    return {"grid": [[chr(65 + rng.int(0, 25)) for _ in range(COLS)] for _ in range(ROWS)]}


def mostly_alternating(rng):
    grid = []
    for _ in range(ROWS):
        a = rng.int(0, 25)
        b = (a + rng.int(1, 25)) % 26
        row = [chr(65 + (a if j % 2 == 0 else b)) for j in range(COLS)]
        for j in rng.sample(list(range(COLS)), 4):
            row[j] = chr(65 + rng.int(0, 25))
        grid.append(row)
    return {"grid": grid}


def flat_rows(rng):
    return {"grid": [[chr(65 + (i * 7) % 26)] * COLS for i in range(ROWS)]}
