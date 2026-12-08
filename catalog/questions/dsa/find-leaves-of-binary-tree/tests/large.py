"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.

A tree is written the usual way: the root first, then the two children of each present node in order,
with null for a missing child, and trailing nulls dropped."""


def full_hundred(rng):
    # A complete tree of 100 nodes, every position filled.
    return {"root": [rng.int(-100, 100) for _ in range(100)]}


def random_hundred(rng):
    # Each present node gets two child slots, and each slot is filled with a high chance, up to 100 nodes.
    out = [rng.int(-100, 100)]
    count = 1
    k = 0
    while k < count:
        for _ in range(2):
            if count < 100 and rng.int(0, 4) > 0:
                out.append(rng.int(-100, 100))
                count += 1
            else:
                out.append(None)
        k += 1
    while out[-1] is None:
        out.pop()
    return {"root": out}


def random_forty(rng):
    # The same rule as random_hundred, stopping at 40 nodes.
    out = [rng.int(-100, 100)]
    count = 1
    k = 0
    while k < count:
        for _ in range(2):
            if count < 40 and rng.int(0, 4) > 0:
                out.append(rng.int(-100, 100))
                count += 1
            else:
                out.append(None)
        k += 1
    while out[-1] is None:
        out.pop()
    return {"root": out}
