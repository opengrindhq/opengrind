"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 1_000_000_000


def tall_grid(rng):
    # 1000 rows of 100 values: the most rows allowed.
    return {"matrix": [[rng.int(-LIMIT, LIMIT) for _ in range(100)] for _ in range(1000)]}


def wide_grid(rng):
    # 100 rows of 1000 values: the most columns allowed.
    return {"matrix": [[rng.int(-LIMIT, LIMIT) for _ in range(1000)] for _ in range(100)]}


def extreme_square(rng):
    # Alternating values at the two limits, in a grid just under the cell limit.
    return {"matrix": [[LIMIT if (i + j) % 2 == 0 else -LIMIT for j in range(316)] for i in range(316)]}
