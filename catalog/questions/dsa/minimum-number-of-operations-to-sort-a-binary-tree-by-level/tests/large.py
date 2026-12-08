"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.

A tree is given in level order. A complete tree of N nodes is just its values in that order."""

N = 100_000


def big_random(rng):
    # A complete tree with every value shuffled: most levels are out of order.
    values = list(range(1, N + 1))
    rng.shuffle(values)
    return {"root": values}


def big_ordered(rng):
    # Values rise level by level, so nothing needs to move.
    return {"root": list(range(1, N + 1))}


def big_reversed(rng):
    # Values fall level by level, so every level is reversed and needs half its nodes swapped.
    return {"root": [N - i for i in range(N)]}


def big_skewed(rng):
    # A chain that goes only to the right: one node per level, a hundred thousand levels deep.
    values = list(range(1, N + 1))
    rng.shuffle(values)
    out = [values[0]]
    for v in values[1:]:
        out += [None, v]
    return {"root": out}
