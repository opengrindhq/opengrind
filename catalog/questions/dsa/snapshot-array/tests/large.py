"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

LENGTH = 50_000
TOTAL = 50_000
MAX_VALUE = 10**9


def _sequence(ops):
    return {"calls": ["SnapshotArray"] + [name for name, _ in ops], "inputs": [[LENGTH]] + [args for _, args in ops]}


def random_mix(rng):
    ops, snaps = [], 0
    for _ in range(TOTAL):
        r = rng.int(0, 9)
        if r < 5:
            ops.append(("set", [rng.int(0, LENGTH - 1), rng.int(0, MAX_VALUE)]))
        elif r < 7 or snaps == 0:
            ops.append(("snap", []))
            snaps += 1
        else:
            ops.append(("get", [rng.int(0, LENGTH - 1), rng.int(0, snaps - 1)]))
    return _sequence(ops)


def hot_index(rng):
    # The first half builds one long history on index 0, a change after every snap. The second half reads
    # index 0 at snap ids near the start, so a linear walk back through the history covers almost all of it.
    ops = []
    while len(ops) < TOTAL // 2:
        ops.append(("snap", []))
        ops.append(("set", [0, rng.int(0, MAX_VALUE)]))
    snaps = len(ops) // 2
    while len(ops) < TOTAL:
        ops.append(("get", [0, rng.int(0, 10)]))
    assert snaps > 10
    return _sequence(ops)


def extreme_values(rng):
    # Values are only ever 0 or the largest allowed value, at both ends of the array.
    ops, snaps = [], 0
    for _ in range(TOTAL):
        r = rng.int(0, 9)
        if r < 5:
            index = rng.int(0, LENGTH - 1) if rng.int(0, 1) else rng.int(0, 1) * (LENGTH - 1)
            ops.append(("set", [index, rng.int(0, 1) * MAX_VALUE]))
        elif r < 7 or snaps == 0:
            ops.append(("snap", []))
            snaps += 1
        else:
            ops.append(("get", [rng.int(0, LENGTH - 1), rng.int(0, snaps - 1)]))
    return _sequence(ops)
