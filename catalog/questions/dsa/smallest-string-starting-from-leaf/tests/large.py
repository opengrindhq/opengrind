"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.

A tree is built as child slots, kids[i] = [left, right] with None for no child, and vals[i] is its letter code,
then written in level order with null gaps."""

LARGE = 8500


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


def _level_order(kids, vals):
    out = [vals[0]]
    queue = [0]
    i = 0
    while i < len(queue):
        node = queue[i]
        i += 1
        for child in kids[node]:
            if child is None:
                out.append(None)
            else:
                out.append(vals[child])
                queue.append(child)
    while out and out[-1] is None:
        out.pop()
    return out


def random_large(rng):
    kids = _random_kids(rng, LARGE)
    vals = [rng.int(0, 25) for _ in range(LARGE)]
    return {"root": _level_order(kids, vals)}


def random_medium(rng):
    kids = _random_kids(rng, 300)
    vals = [rng.int(0, 25) for _ in range(300)]
    return {"root": _level_order(kids, vals)}


def chain_large(rng):
    # One path of 8,500 nodes that always turns left, with every letter from a to z along it.
    kids = [[i + 1, None] for i in range(LARGE - 1)] + [[None, None]]
    vals = [i % 26 for i in range(LARGE)]
    return {"root": _level_order(kids, vals)}


def caterpillar_large(rng):
    # A spine of 4,250 nodes, each with a leaf beside it. Every letter is 'a', so the shortest word wins.
    spine = LARGE // 2
    kids = []
    for i in range(spine):
        leaf = spine + i
        kids.append([i + 1, leaf] if i < spine - 1 else [leaf, None])
    kids += [[None, None] for _ in range(spine)]
    vals = [0] * LARGE
    return {"root": _level_order(kids, vals)}
