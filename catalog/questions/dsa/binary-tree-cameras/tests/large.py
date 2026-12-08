"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.

A tree is built as child slots, kids[i] = [left, right] with None for no child, then written in level order
with null gaps. Every node's value is 0."""

LARGE = 1000


def _random_kids(rng, count):
    kids = [[None, None]]
    free = [(0, 0), (0, 1)]  # empty child slots as (parent, side)
    for i in range(1, count):
        k = rng.int(0, len(free) - 1)
        parent, side = free[k]
        free[k] = free[-1]
        free.pop()
        kids.append([None, None])
        kids[parent][side] = i
        free.append((i, 0))
        free.append((i, 1))
    return kids


def _level_order(kids):
    out = [0]
    queue = [0]
    i = 0
    while i < len(queue):
        node = queue[i]
        i += 1
        for child in kids[node]:
            if child is None:
                out.append(None)
            else:
                out.append(0)
                queue.append(child)
    while out and out[-1] is None:
        out.pop()
    return out


def random_small_a(rng):
    return {"root": _level_order(_random_kids(rng, 14))}


def random_small_b(rng):
    return {"root": _level_order(_random_kids(rng, 20))}


def random_large(rng):
    return {"root": _level_order(_random_kids(rng, LARGE))}


def left_chain(rng):
    # A single path of 1,000 nodes that always turns left: the deepest case.
    kids = [[i + 1, None] for i in range(LARGE - 1)] + [[None, None]]
    return {"root": _level_order(kids)}


def zigzag(rng):
    # A single path of 1,000 nodes that turns left and right in turn.
    kids = [[i + 1, None] if i % 2 == 0 else [None, i + 1] for i in range(LARGE - 1)] + [[None, None]]
    return {"root": _level_order(kids)}
