"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The rows are sorted from largest to smallest, as the statement requires."""

SHOPS = 10
ITEMS = 10_000


def random_grid(rng):
    rows = []
    for _ in range(SHOPS):
        row = [rng.int(1, 1_000_000) for _ in range(ITEMS)]
        row.sort(reverse=True)
        rows.append(row)
    return {"values": rows}


def all_max(rng):
    return {"values": [[1_000_000] * ITEMS for _ in range(SHOPS)]}


def narrow_values(rng):
    rows = []
    for _ in range(SHOPS):
        row = [rng.int(1, 3) for _ in range(ITEMS)]
        row.sort(reverse=True)
        rows.append(row)
    return {"values": rows}
