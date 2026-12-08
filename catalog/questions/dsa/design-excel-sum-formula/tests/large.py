"""Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""

LETTERS = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"


def triple_chain(rng):
    # Column A from row 2 down: each formula names the cell above it three times.
    calls = ["Excel", "set"] + ["sum"] * 25 + ["get"]
    inputs = [[26, "A"], [1, "A", 100]]
    for row in range(2, 27):
        inputs.append([row, "A", ["A%d" % (row - 1)] * 3])
    inputs.append([26, "A"])
    return {"calls": calls, "inputs": inputs}


def _items(rng, row, width):
    # One to three strings naming at most three cells, all in rows above `row`.
    items, budget = [], 3
    while budget > 0 and (not items or rng.int(0, 2) > 0):
        col = LETTERS[rng.int(0, width - 1)]
        if budget >= 2 and row >= 3 and rng.int(0, 1) == 1:
            top = rng.int(1, row - 2)
            items.append("%s%d:%s%d" % (col, top, col, top + 1))
            budget -= 2
        else:
            items.append("%s%d" % (col, rng.int(1, row - 1)))
            budget -= 1
    return items


def _sheet(rng, ops):
    height = rng.int(2, 26)
    width = rng.int(1, 26)
    calls = ["Excel"]
    inputs = [[height, LETTERS[width - 1]]]
    for _ in range(ops):
        kind = rng.int(0, 3)
        row = rng.int(1, height)
        column = LETTERS[rng.int(0, width - 1)]
        if kind == 0:
            calls.append("set")
            inputs.append([row, column, rng.int(0, 100)])
        elif kind == 1:
            calls.append("get")
            inputs.append([row, column])
        else:
            row = rng.int(2, height)
            calls.append("sum")
            inputs.append([row, column, _items(rng, row, width)])
    return {"calls": calls, "inputs": inputs}


def random_small(rng):
    return _sheet(rng, 60)


def random_full(rng):
    return _sheet(rng, 900)
