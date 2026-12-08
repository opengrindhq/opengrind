"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.

A tree is written the usual way: the root first, then the two children of each present node in order,
with null for a missing child, and trailing nulls dropped."""


def full_ten_thousand(rng):
    # A complete tree of 10000 nodes, every position filled.
    return {"root": [rng.int(-1000, 1000) for _ in range(10000)]}


def ragged_ten_thousand(rng):
    # Each present node gets two child slots, and each slot is filled with a high chance, up to 10000 nodes.
    out = [rng.int(-1000, 1000)]
    count = 1
    k = 0
    while k < count:
        for _ in range(2):
            if count < 10000 and rng.int(0, 9) < 9:
                out.append(rng.int(-1000, 1000))
                count += 1
            else:
                out.append(None)
        k += 1
    while out[-1] is None:
        out.pop()
    return {"root": out}
