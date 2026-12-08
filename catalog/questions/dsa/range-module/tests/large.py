"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

OPS = ["add_range", "query_range", "remove_range"]


def _calls(rng, low, high, count):
    calls = ["RangeModule"]
    inputs = [[]]
    for _ in range(count):
        left = rng.int(low, high - 1)
        right = rng.int(left + 1, high)
        calls.append(OPS[rng.int(0, 2)])
        inputs.append([left, right])
    return {"calls": calls, "inputs": inputs}


def dense_ops(rng):
    # Coordinates share a small span, so ranges overlap, touch, split and merge constantly.
    return _calls(rng, 1, 50_000, 10_000)


def sparse_ops(rng):
    # Coordinates cover the whole allowed span, so tracked stretches stay few and far apart.
    return _calls(rng, 1, 1_000_000_000, 10_000)
