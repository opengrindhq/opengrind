"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

SIZE = 50


def _shuffled_grid(rng):
    # Every value from 0 to SIZE * SIZE - 1 appears once, in a random layout.
    values = list(range(SIZE * SIZE))
    rng.shuffle(values)
    return [values[r * SIZE:(r + 1) * SIZE] for r in range(SIZE)]


def random_grid(rng):
    costs = [[rng.int(1, 100) for _ in range(SIZE)] for _ in range(SIZE * SIZE)]
    return {"grid": _shuffled_grid(rng), "move_cost": costs}


def extreme_costs(rng):
    # Every step costs either the least or the most allowed, so the walk choices really matter.
    costs = [[rng.int(0, 1) * 99 + 1 for _ in range(SIZE)] for _ in range(SIZE * SIZE)]
    return {"grid": _shuffled_grid(rng), "move_cost": costs}


def flat_costs(rng):
    # Every step costs 1, so only the cell values decide the answer.
    costs = [[1] * SIZE for _ in range(SIZE * SIZE)]
    return {"grid": _shuffled_grid(rng), "move_cost": costs}
