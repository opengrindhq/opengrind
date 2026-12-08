"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the call sequence. Expected outputs are computed by the build, never written here."""


def _count(items):
    total = 0
    for x in items:
        total += _count(x) if isinstance(x, list) else 1
    return total


def _calls(nested):
    # Build the iterator, then ask has_next and next in turn until the whole list is read, then once more.
    n = _count(nested)
    calls = ["NestedIterator"] + ["has_next", "next"] * n + ["has_next"]
    return {"calls": calls, "inputs": [[nested]] + [[] for _ in range(len(calls) - 1)]}


def mixed_big(rng):
    def block(depth):
        items = []
        for _ in range(rng.int(1, 40)):
            if depth < 3 and rng.int(1, 4) == 1:
                items.append(block(depth + 1))
            else:
                items.append(rng.int(-1000000, 1000000))
        return items

    top = []
    for _ in range(500):
        if rng.int(1, 3) == 1:
            top.append(rng.int(-1000000, 1000000))
        else:
            top.append(block(1))
    return _calls(top)


def deep_chain(rng):
    # Each level holds one number and then the next level, a hundred levels deep counting the top list.
    inner = []
    for _ in range(99):
        inner = [rng.int(-1000000, 1000000), inner]
    return _calls([inner])


def extremes(rng):
    def pick():
        return 1000000 if rng.int(0, 1) == 1 else -1000000

    top = [[pick() for _ in range(25)] for _ in range(500)]
    return _calls(top)
