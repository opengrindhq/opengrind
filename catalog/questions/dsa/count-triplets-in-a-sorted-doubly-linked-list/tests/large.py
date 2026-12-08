"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def _chain(values):
    # Node i holds values[i]; its next is node i + 1, and the last node has no next.
    return [[v, i + 1 if i + 1 < len(values) else None, None] for i, v in enumerate(values)]


def random_list(rng):
    values = sorted(rng.sample(range(-100_000, 100_001), N))
    return {"head": _chain(values), "x": rng.int(-300_000, 300_000)}


def even_values(rng):
    # Three even values always add up to an even number, so an odd target has no triplet.
    return {"head": _chain(list(range(2, 2 * N + 1, 2))), "x": 1}


def dense_values(rng):
    # A run of consecutive values around zero: a target of zero has many triplets.
    return {"head": _chain(list(range(-500, 500))), "x": 0}


def spread_values(rng):
    # Values across the whole allowed range, with a target at the top of its range.
    values = sorted(rng.sample(range(-100_000, 100_001), N))
    return {"head": _chain(values), "x": 300_000}
