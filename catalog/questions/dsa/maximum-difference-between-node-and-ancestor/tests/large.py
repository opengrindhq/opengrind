"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Trees are written in level order, with null for a missing child.
Expected outputs are computed by the build, never written here."""


def _sparse_tree(rng, count):
    # Random shape with at most `count` nodes. Every node that exists is visited in level order, and each
    # visited node gets its two child slots written: a value, or null. The root always gets a left child.
    out = [rng.int(0, 100000)]
    queue, head, made = [0], 0, 1
    while head < len(queue):
        head += 1
        for _ in range(2):
            if made < count and (made == 1 or rng.int(1, 100) <= 70):
                out.append(rng.int(0, 100000))
                queue.append(len(out) - 1)
                made += 1
            else:
                out.append(None)
    while out[-1] is None:
        out.pop()
    return out


def deep_chain(rng):
    # 5000 nodes in a straight line down the right side: the tree is 5000 levels deep.
    out = []
    for _ in range(5000):
        out += [rng.int(0, 100000), None]
    out.pop()
    return {"root": out}


def complete_max(rng):
    # A full tree of 5000 nodes, written level by level with no gaps.
    return {"root": [rng.int(0, 100000) for _ in range(5000)]}


def sparse_max(rng):
    return {"root": _sparse_tree(rng, 5000)}


def sparse_mid(rng):
    return {"root": _sparse_tree(rng, rng.int(20, 300))}
