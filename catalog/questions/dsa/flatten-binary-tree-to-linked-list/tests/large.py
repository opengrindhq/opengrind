"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

MAX_NODES = 2000


def deep_left_chain(rng):
    # A left-leaning chain of 2000 nodes: each node has only a left child, one depth below the last.
    out = [rng.int(-100, 100)]
    for _ in range(MAX_NODES - 1):
        out.append(rng.int(-100, 100))
        out.append(None)
    while out and out[-1] is None:
        out.pop()
    return {"root": out}


def full_max(rng):
    # Written with no gaps, this is a complete tree: each node's children are the next two entries.
    return {"root": [rng.int(-100, 100) for _ in range(MAX_NODES)]}


def random_small(rng):
    return {"root": _random_tree(rng, rng.int(5, 30))}


def random_mid(rng):
    return {"root": _random_tree(rng, 300)}


def random_max(rng):
    return {"root": _random_tree(rng, MAX_NODES)}


def _random_tree(rng, n):
    # Writes the tree in level order. Every node that is present gets two child slots, filled or null.
    out = [rng.int(-100, 100)]
    made = 1
    expanded = 0
    while expanded < made:
        expanded += 1
        for _ in range(2):
            if made < n and rng.int(0, 2) > 0:
                out.append(rng.int(-100, 100))
                made += 1
            else:
                out.append(None)
    while out[-1] is None:
        out.pop()
    return out
