"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

CALLS = 100000


def _stream(ops):
    # ops: (method name, arguments) pairs, in call order; the class is built first with no arguments.
    return {"calls": ["Fancy"] + [name for name, _ in ops], "inputs": [[]] + [args for _, args in ops]}


def mixed_stream(rng):
    # Every kind of call in random order, with reads that often point past the end.
    ops = []
    for _ in range(CALLS):
        kind = rng.int(0, 3)
        if kind == 0:
            ops.append(("append", [rng.int(1, 100)]))
        elif kind == 1:
            ops.append(("add_all", [rng.int(1, 100)]))
        elif kind == 2:
            ops.append(("mult_all", [rng.int(1, 100)]))
        else:
            ops.append(("get_index", [rng.int(0, 100000)]))
    return _stream(ops)


def multiply_heavy(rng):
    # A short sequence multiplied again and again, so the values wrap around the modulus many times.
    ops = []
    for i in range(CALLS):
        if i < 200:
            ops.append(("append", [rng.int(1, 100)]))
        elif i % 50 == 0:
            ops.append(("get_index", [rng.int(0, 199)]))
        else:
            ops.append(("mult_all", [rng.int(2, 100)]))
    return _stream(ops)


def appends_then_changes(rng):
    # A long run of appends first, then changes and reads on the whole sequence.
    ops = [("append", [rng.int(1, 100)]) for _ in range(60000)]
    for _ in range(CALLS - 60000):
        kind = rng.int(0, 2)
        if kind == 0:
            ops.append(("add_all", [rng.int(1, 100)]))
        elif kind == 1:
            ops.append(("mult_all", [rng.int(1, 100)]))
        else:
            ops.append(("get_index", [rng.int(0, 59999)]))
    return _stream(ops)
