"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def _grid(rng):
    values = sorted(rng.sample(list(range(-10_000, 10_001)), 10_000))
    rows = [values[i * 100:(i + 1) * 100] for i in range(100)]
    return values, rows


def grid_hit(rng):
    values, rows = _grid(rng)
    return {"matrix": rows, "target": values[rng.int(0, 9_999)]}


def grid_miss(rng):
    values, rows = _grid(rng)
    present = set(values)
    while True:
        target = rng.int(-10_000, 10_000)
        if target not in present:
            return {"matrix": rows, "target": target}


def grid_last(rng):
    values, rows = _grid(rng)
    return {"matrix": rows, "target": values[-1]}
