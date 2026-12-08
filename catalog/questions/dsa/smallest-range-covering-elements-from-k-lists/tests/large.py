"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LISTS = 3500


def random_rows(rng):
    # Each list has a random length from 1 to 50, sorted, with values across the whole range.
    rows = []
    for _ in range(LISTS):
        length = rng.int(1, 50)
        rows.append(sorted(rng.int(-100_000, 100_000) for _ in range(length)))
    return {"nums": rows}


def full_rows(rng):
    # Every list is at the length limit, so the input is as large as the constraints allow.
    return {"nums": [sorted(rng.int(-100_000, 100_000) for _ in range(50)) for _ in range(LISTS)]}


def shared_band(rng):
    # Values drawn from a narrow band, so many lists hold the same numbers.
    rows = []
    for _ in range(LISTS):
        length = rng.int(1, 50)
        rows.append(sorted(rng.int(-50, 50) for _ in range(length)))
    return {"nums": rows}
