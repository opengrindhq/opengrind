"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIZE = 25


def flat_grid(rng):
    # Every value at the limit, and a shift count past the row length.
    return {"mat": [[25] * SIZE for _ in range(SIZE)], "k": 37}


def random_grid(rng):
    return {"mat": [[rng.int(1, 25) for _ in range(SIZE)] for _ in range(SIZE)], "k": rng.int(1, 50)}


def period_grid(rng):
    # Each row repeats a five-value pattern, so a shift of five brings it back.
    rows = []
    for _ in range(SIZE):
        pattern = [rng.int(1, 25) for _ in range(5)]
        rows.append([pattern[j % 5] for j in range(SIZE)])
    return {"mat": rows, "k": 5}


def single_row(rng):
    # One long row; a shift of 50 on a row of 25 is a full cycle, so the row must come back unchanged.
    return {"mat": [[rng.int(1, 25) for _ in range(SIZE)]], "k": 50}
