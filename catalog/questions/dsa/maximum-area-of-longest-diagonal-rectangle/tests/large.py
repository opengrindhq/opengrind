"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100
TILES = ((3, 4), (4, 3), (5, 5), (1, 7))


def random_dims(rng):
    return {"dimensions": [[rng.int(1, 100), rng.int(1, 100)] for _ in range(N)]}


def tiles(rng):
    # Four shapes repeated, so the diagonal and area ties come up again and again.
    return {"dimensions": [list(TILES[rng.int(0, 3)]) for _ in range(N)]}


def at_limit(rng):
    # Every rectangle at the largest size: the largest possible area.
    return {"dimensions": [[100, 100] for _ in range(N)]}
