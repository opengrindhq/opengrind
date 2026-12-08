"""Generators for the generated tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.
A tree is written in level order, with None for a missing child."""


def _random_tree(rng, n):
    # Each node that is already in the tree gets two child slots, filled at random until n nodes exist.
    out = [rng.int(1, 10_000)]
    nodes = 1
    head = 0
    while head < nodes:
        for _ in range(2):
            if nodes < n and rng.int(0, 2) > 0:
                out.append(rng.int(1, 10_000))
                nodes += 1
            else:
                out.append(None)
        head += 1
    while out and out[-1] is None:
        out.pop()
    return out


def random_small(rng):
    return {"root": _random_tree(rng, rng.int(4, 12))}


def random_large(rng):
    return {"root": _random_tree(rng, 50_000)}


def chain_large(rng):
    # Every node has one child, down to 50,000 levels. Written as: root, then (value, gap) for each next node.
    values = [rng.int(1, 10_000) for _ in range(50_000)]
    root = [values[0]]
    for v in values[1:]:
        root += [v, None]
    root.pop()
    return {"root": root}


def balanced_large(rng):
    # A complete tree of 50,000 nodes with random values.
    return {"root": [rng.int(1, 10_000) for _ in range(50_000)]}


def full_limit(rng):
    # A complete tree of 50,000 nodes, every node at the value limit.
    return {"root": [10_000] * 50_000}
