"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def terrain(rng):
    h, row = 50000, []
    for _ in range(20000):
        h = min(100000, max(0, h + rng.int(-4000, 4000)))
        row.append(h)
    return {"height": row}


def deep_basin(rng):
    return {"height": [100000] + [0] * 19998 + [100000]}


def falling_then_wall(rng):
    return {"height": [99999 - 5 * i for i in range(19999)] + [100000]}
