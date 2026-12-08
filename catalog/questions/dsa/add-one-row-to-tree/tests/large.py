"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Trees are written in level order, with null for a missing child.
Expected outputs are computed by the build, never written here."""


def _sparse_tree(rng, count):
    # Random shape with at most `count` nodes, written level by level. Each node that exists writes its two
    # child slots: a value, or null. The root always gets a left child.
    out = [rng.int(-100, 100)]
    queue, head, made = [0], 0, 1
    while head < len(queue):
        head += 1
        for _ in range(2):
            if made < count and (made == 1 or rng.int(1, 100) <= 70):
                out.append(rng.int(-100, 100))
                queue.append(len(out) - 1)
                made += 1
            else:
                out.append(None)
    while out[-1] is None:
        out.pop()
    return out


def _chain(rng):
    # 10000 nodes in a straight line down the right side: the tree is 10000 levels deep.
    out = []
    for _ in range(10000):
        out += [rng.int(-100, 100), None]
    out.pop()
    return out


def chain_mid(rng):
    return {"root": _chain(rng), "val": rng.int(-100000, 100000), "depth": 5000}


def chain_top(rng):
    return {"root": _chain(rng), "val": rng.int(-100000, 100000), "depth": 1}


def sparse_max(rng):
    # Up to 10000 nodes; a tree that size has at least 14 levels, so depths 2 to 4 are valid.
    root = _sparse_tree(rng, 10000)
    return {"root": root, "val": rng.int(-100000, 100000), "depth": rng.int(2, 4)}


def sparse_mid(rng):
    # At least 10 nodes, so the tree has at least 2 levels and depths 1 to 3 are valid.
    root = _sparse_tree(rng, rng.int(10, 300))
    return {"root": root, "val": rng.int(-100000, 100000), "depth": rng.int(1, 3)}
