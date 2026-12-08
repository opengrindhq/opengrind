"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_rows(rng):
    return {
        "properties": [[rng.int(1, 100) for _ in range(N)] for _ in range(N)],
        "k": 45,
    }


def blocks(rng):
    # Rows in the same block of ten draw from the same ten values, so each block forms its own group.
    rows = []
    for i in range(N):
        base = 10 * (i % 10)
        rows.append([base + rng.int(1, 10) for _ in range(N)])
    return {"properties": rows, "k": 5}


def single_column(rng):
    # One value per row and k = 1: rows join when they hold the same value.
    return {"properties": [[rng.int(1, 100)] for _ in range(N)], "k": 1}
