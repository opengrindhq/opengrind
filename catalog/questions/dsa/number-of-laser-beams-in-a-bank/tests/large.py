"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ROWS = 500
COLS = 500


def _row(rng, density):
    # density is out of ten: a cell holds a device when a roll from 1 to 10 is at most density.
    return "".join("1" if rng.int(1, 10) <= density else "0" for _ in range(COLS))


def full_bank(rng):
    return {"bank": ["1" * COLS for _ in range(ROWS)]}


def random_bank(rng):
    return {"bank": [_row(rng, 4) for _ in range(ROWS)]}


def sparse_bank(rng):
    # Six rows in ten are empty, so the busy rows are separated by long gaps.
    bank = []
    for _ in range(ROWS):
        if rng.int(1, 10) <= 6:
            bank.append("0" * COLS)
        else:
            bank.append(_row(rng, 2))
    return {"bank": bank}
