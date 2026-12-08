"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

COUNT = 2_500
LIST_LEN = 100


def _random_tree(rng):
    # Nodes are added breadth first; each child slot is filled most of the time.
    vals = [rng.int(1, 100)]
    kids = [[None, None]]
    queue = [0]
    head = 0
    while head < len(queue) and len(vals) < COUNT:
        node = queue[head]
        head += 1
        for side in range(2):
            if len(vals) < COUNT and rng.int(0, 9) < 8:
                vals.append(rng.int(1, 100))
                kids.append([None, None])
                kids[node][side] = len(vals) - 1
                queue.append(len(vals) - 1)
    return vals, kids


def _serialize(vals, kids):
    # Level order: each node that exists lists its two children, with null for a missing one.
    out = [vals[0]]
    queue = [0]
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        for child in kids[node]:
            if child is None:
                out.append(None)
            else:
                out.append(vals[child])
                queue.append(child)
    while out[-1] is None:
        out.pop()
    return out


def random_match(rng):
    # A random tree, and a list read off a random downward path in it: a match exists.
    vals, kids = _random_tree(rng)
    node = rng.int(0, len(vals) - 1)
    path = [vals[node]]
    for _ in range(LIST_LEN - 1):
        options = [c for c in kids[node] if c is not None]
        if not options:
            break
        node = options[rng.int(0, len(options) - 1)]
        path.append(vals[node])
    return {"head": path, "root": _serialize(vals, kids)}


def deep_chain(rng):
    # A left-leaning chain of 2,500 nodes; the list is the bottom 100 values of the chain.
    vals = [rng.int(1, 100) for _ in range(COUNT)]
    kids = [[i + 1 if i + 1 < COUNT else None, None] for i in range(COUNT)]
    return {"head": vals[COUNT - LIST_LEN:], "root": _serialize(vals, kids)}


def all_ones_miss(rng):
    # Every tree value is 1 and the list ends in a 2, which is never in the tree: every start is searched.
    vals, kids = _random_tree(rng)
    vals = [1] * len(vals)
    return {"head": [1] * (LIST_LEN - 1) + [2], "root": _serialize(vals, kids)}
