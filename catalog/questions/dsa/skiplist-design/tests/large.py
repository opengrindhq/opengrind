"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def _sequence(ops):
    # The class is built first with no arguments, then each (method, value) runs in order.
    return {"calls": ["Skiplist"] + [name for name, _ in ops], "inputs": [[]] + [[value] for _, value in ops]}


def mixed_operations(rng):
    # 50,000 calls of random kinds on random values in the full range.
    ops = []
    for _ in range(50000):
        name = ["add", "search", "erase"][rng.int(0, 2)]
        ops.append((name, rng.int(0, 20000)))
    return _sequence(ops)


def heavy_duplicates(rng):
    # Only 40 distinct values, so most adds stack copies of the same number and erases chip at them.
    values = rng.sample(range(0, 20001), 40)
    ops = [("add", values[rng.int(0, 39)]) for _ in range(30000)]
    ops += [("erase", values[rng.int(0, 39)]) for _ in range(10000)]
    ops += [("search", values[rng.int(0, 39)]) for _ in range(10000)]
    return _sequence(ops)


def sorted_then_thinned(rng):
    # Values arrive in order, every other one is erased, then the whole range is searched in a shuffled order.
    searches = list(range(0, 20000))
    rng.shuffle(searches)
    ops = [("add", v) for v in range(0, 20000)]
    ops += [("erase", v) for v in range(0, 20000, 2)]
    ops += [("search", v) for v in searches]
    return _sequence(ops)
