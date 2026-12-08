"""Generators for the generated tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.
A tree is written in level order, with None for a missing child."""


def _random_tree(rng, n):
    # Each node that is already in the tree gets two child slots, filled at random until n nodes exist.
    out = [rng.int(1, 1_000_000)]
    nodes = 1
    head = 0
    while head < nodes:
        for _ in range(2):
            if nodes < n and rng.int(0, 2) > 0:
                out.append(rng.int(1, 1_000_000))
                nodes += 1
            else:
                out.append(None)
        head += 1
    while out and out[-1] is None:
        out.pop()
    return out


def random_small(rng):
    n = rng.int(8, 20)
    return {"root": _random_tree(rng, n), "k": rng.int(1, 5)}


def random_large(rng):
    return {"root": _random_tree(rng, 80_000), "k": rng.int(1, 25)}


def complete_max(rng):
    # A complete tree of 100,000 nodes, every node at the value limit.
    return {"root": [1_000_000] * 100_000, "k": 1}


def complete_no_answer(rng):
    # A complete tree of 100,000 nodes with random values: about 17 levels, so k = n has no answer.
    return {"root": [rng.int(1, 1_000_000) for _ in range(100_000)], "k": 100_000}


def deep_chain(rng):
    # Every node has one child, down to 60,000 levels. Written as: root, then (value, gap) for each next node.
    values = [rng.int(1, 1_000_000) for _ in range(60_000)]
    root = [values[0]]
    for v in values[1:]:
        root += [v, None]
    root.pop()
    return {"root": root, "k": rng.int(1, 60_000)}
