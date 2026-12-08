"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LIMIT = 10_000


def random_tree(rng):
    # Level order, with null for a missing child. Each present node gets two child slots, and each slot
    # holds a node with 80 percent chance, until the tree has 10,000 nodes.
    out = [rng.int(-10_000, 10_000)]
    count = 1
    i = 0
    while i < len(out):
        if out[i] is not None:
            for _ in range(2):
                if count < LIMIT and rng.int(0, 9) < 8:
                    out.append(rng.int(-10_000, 10_000))
                    count += 1
                else:
                    out.append(None)
        i += 1
    while out and out[-1] is None:
        out.pop()
    return {"root": out}


def full_tree(rng):
    # A complete tree of 10,000 nodes, every value at the top of the range.
    return {"root": [10_000] * LIMIT}


def left_chain(rng):
    # One long branch to the left, the deepest tree the limits allow. A recursive walk must survive it.
    out = [rng.int(-10_000, 10_000)]
    for _ in range(LIMIT - 1):
        out += [rng.int(-10_000, 10_000), None]
    while out[-1] is None:
        out.pop()
    return {"root": out}
