"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _points(rng, side, count):
    # Distinct points on a side-by-side square grid, drawn without repeats.
    cells = rng.sample(range(side * side), count)
    return [[c // side, c % side] for c in cells]


def dense_random(rng):
    points = _points(rng, 1000, 20)
    return {"workers": points[:10], "bikes": points[10:]}


def clustered(rng):
    points = _points(rng, 40, 20)
    return {"workers": points[:10], "bikes": points[10:]}


def mid_random(rng):
    points = _points(rng, 1000, 18)
    return {"workers": points[:8], "bikes": points[8:]}
