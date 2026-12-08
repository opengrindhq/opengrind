"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

TOTAL = 100_000


def long_row(rng):
    return {"nums": [[rng.int(1, 100_000) for _ in range(TOTAL)]]}


def ragged_random(rng):
    rows, total = [], 0
    while total < TOTAL:
        length = min(rng.int(1, 9), TOTAL - total)
        rows.append([rng.int(1, 100_000) for _ in range(length)])
        total += length
    return {"nums": rows}


def one_column(rng):
    return {"nums": [[rng.int(1, 100_000)] for _ in range(TOTAL)]}
