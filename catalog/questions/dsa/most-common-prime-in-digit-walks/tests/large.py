"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

ROWS = 6
COLS = 6


def random_grid(rng):
    return {"mat": [[rng.int(1, 9) for _ in range(COLS)] for _ in range(ROWS)]}


def ones_grid(rng):
    # Every walk builds 1, 11, 111, ...; the only prime above 10 is 11 itself, and it turns up in many places.
    return {"mat": [[1] * COLS for _ in range(ROWS)]}


def nines_grid(rng):
    # Every number built is made of nines, so each one is divisible by three or by eleven: no prime at all.
    return {"mat": [[9] * COLS for _ in range(ROWS)]}
