"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_board(rng):
    # Nine stones dropped into random cells, so piles and gaps both appear.
    counts = [0] * 9
    for _ in range(9):
        counts[rng.int(0, 8)] += 1
    return {"grid": [counts[0:3], counts[3:6], counts[6:9]]}


def single_pile(rng):
    # All nine stones in one cell: the largest single value the grid allows.
    counts = [0] * 9
    counts[rng.int(0, 8)] = 9
    return {"grid": [counts[0:3], counts[3:6], counts[6:9]]}


def two_piles(rng):
    # Two cells hold four and five stones, the rest are empty.
    counts = [0] * 9
    first = rng.int(0, 8)
    second = (first + rng.int(1, 8)) % 9
    counts[first] = 4
    counts[second] = 5
    return {"grid": [counts[0:3], counts[3:6], counts[6:9]]}
