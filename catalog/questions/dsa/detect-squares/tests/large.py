"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def _session(ops):
    # The constructor takes no arguments; each later call is one add or count, with its arguments in a list.
    return {"calls": ["DetectSquares"] + [name for name, _ in ops], "inputs": [[]] + [args for _, args in ops]}


def random_queries(rng):
    ops = []
    for _ in range(1500):
        ops.append(("add", [[rng.int(0, 1000), rng.int(0, 1000)]]))
        ops.append(("count", [[rng.int(0, 1000), rng.int(0, 1000)]]))
    return _session(ops)


def dense_grid(rng):
    ops = []
    for _ in range(1500):
        ops.append(("add", [[rng.int(0, 30), rng.int(0, 30)]]))
        ops.append(("count", [[rng.int(0, 30), rng.int(0, 30)]]))
    return _session(ops)


def repeated_corners(rng):
    corners = [[x, y] for x in (0, 500, 1000) for y in (0, 500, 1000)]
    ops = []
    for _ in range(1500):
        ops.append(("add", [list(corners[rng.int(0, 8)])]))
        ops.append(("count", [list(corners[rng.int(0, 8)])]))
    return _session(ops)
