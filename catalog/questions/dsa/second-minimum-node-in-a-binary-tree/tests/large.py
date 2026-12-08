"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

MAX_VALUE = 2 ** 31 - 1
NODES = 25


def build(rng, nodes, low, high):
    # A tree with an odd number of nodes. Every parent takes the smaller value of its two children.
    if nodes == 1:
        return [rng.int(low, high)]
    left_nodes = 2 * rng.int(0, (nodes - 3) // 2) + 1
    right_nodes = nodes - 1 - left_nodes
    left = build(rng, left_nodes, low, high)
    right = build(rng, right_nodes, low, high)
    return [min(left[0], right[0]), left, right]


def level_order(tree):
    # Level order with None for each missing child of a present node, trailing gaps dropped.
    out = []
    queue = [tree]
    i = 0
    while i < len(queue):
        node = queue[i]
        i += 1
        if node is None:
            out.append(None)
            continue
        out.append(node[0])
        if len(node) == 1:
            queue.append(None)
            queue.append(None)
        else:
            queue.append(node[1])
            queue.append(node[2])
    while out and out[-1] is None:
        out.pop()
    return out


def random_tree(rng):
    return {"root": level_order(build(rng, NODES, 1, MAX_VALUE))}


def tight_values_tree(rng):
    return {"root": level_order(build(rng, NODES, MAX_VALUE - 1000, MAX_VALUE))}
