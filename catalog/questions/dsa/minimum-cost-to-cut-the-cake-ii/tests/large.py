"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

MAX_SIDE = 100000


def random_cake_1e5(rng):
    # Both sides at the limit, with a random price on every line.
    horizontal = [rng.int(1, 1000) for _ in range(MAX_SIDE - 1)]
    vertical = [rng.int(1, 1000) for _ in range(MAX_SIDE - 1)]
    return {"m": MAX_SIDE, "n": MAX_SIDE, "horizontal_cut": horizontal, "vertical_cut": vertical}


def equal_cost_1e5(rng):
    # Every line costs the most it can, so the answer is as large as the limits allow.
    return {"m": MAX_SIDE, "n": MAX_SIDE, "horizontal_cut": [1000] * (MAX_SIDE - 1), "vertical_cut": [1000] * (MAX_SIDE - 1)}


def one_column_1e5(rng):
    # A single column: only horizontal lines, and a long list of them.
    return {"m": MAX_SIDE, "n": 1, "horizontal_cut": [rng.int(1, 1000) for _ in range(MAX_SIDE - 1)], "vertical_cut": []}
