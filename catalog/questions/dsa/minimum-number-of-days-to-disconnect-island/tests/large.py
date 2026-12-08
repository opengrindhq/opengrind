"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def full_land(rng):
    # Every cell is land at the largest size.
    return {"grid": [[1] * 30 for _ in range(30)]}


def border_ring(rng):
    # Land only on the outer edge, water inside: one long loop with no single cell whose removal splits it.
    return {"grid": [[1 if r in (0, 29) or c in (0, 29) else 0 for c in range(30)] for r in range(30)]}


def dense_random(rng):
    # About nine cells in ten are land, so the grid has many shapes and holes.
    return {"grid": [[1 if rng.int(1, 10) <= 9 else 0 for _ in range(30)] for _ in range(30)]}
