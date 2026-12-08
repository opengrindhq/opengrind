"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def long_tall(rng):
    # The most rows allowed, with a text that fills about 200 columns.
    rows = 1000
    n = 20000
    letters = "abcdefghijklmnopqrstuvwxyz "
    text = [letters[rng.int(0, 26)] for _ in range(n - 1)] + [letters[rng.int(0, 25)]]
    cols = 0
    cap = 0
    while cap < n:
        cols += 1
        cap += min(rows, cols)
    grid = [[" "] * cols for _ in range(rows)]
    i = 0
    for k in range(cols):
        for r in range(rows):
            c = k + r
            if c >= cols:
                break
            if i < n:
                grid[r][c] = text[i]
            i += 1
    encoded = "".join("".join(row) for row in grid)
    return {"encoded_text": encoded, "rows": rows}


def long_narrow(rng):
    # Three rows and a text of 200,000 characters: a very wide grid.
    rows = 3
    n = 200000
    letters = "abcdefghijklmnopqrstuvwxyz "
    text = [letters[rng.int(0, 26)] for _ in range(n - 1)] + [letters[rng.int(0, 25)]]
    cols = 0
    cap = 0
    while cap < n:
        cols += 1
        cap += min(rows, cols)
    grid = [[" "] * cols for _ in range(rows)]
    i = 0
    for k in range(cols):
        for r in range(rows):
            c = k + r
            if c >= cols:
                break
            if i < n:
                grid[r][c] = text[i]
            i += 1
    encoded = "".join("".join(row) for row in grid)
    return {"encoded_text": encoded, "rows": rows}
