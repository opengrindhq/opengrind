"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 30000


def full_chain(rng):
    # A straight chain: each node has one child, on the left, and every value is at the limit.
    root = [1000]
    for _ in range(N - 1):
        root += [1000, None]
    return {"root": root}


def negative_chain(rng):
    root = [-1000]
    for _ in range(N - 1):
        root += [-1000, None]
    return {"root": root}


def random_complete(rng):
    # A full tree with every position filled, in level order, so each node has its two children.
    return {"root": [rng.int(-1000, 1000) for _ in range(N)]}


def zigzag_chain(rng):
    # A chain of 30,000 nodes that turns left or right at random, one child per node.
    root = [rng.int(-1000, 1000)]
    for _ in range(N - 1):
        value = rng.int(-1000, 1000)
        if rng.int(0, 1) == 0:
            root += [value, None]
        else:
            root += [None, value]
    return {"root": root}


def deep_comb(rng):
    # A spine of 15,000 nodes, each with a leaf on its right. The top two thirds of the spine are negative,
    # the bottom third is positive, so the best path sits deep down the spine and never touches the root.
    depth = N // 2
    top = depth * 2 // 3
    spine = [rng.int(-1000, -500) if i < top else rng.int(500, 1000) for i in range(depth)]
    leaves = [rng.int(-1000, 1000) for _ in range(depth)]

    def value(node):
        return spine[node[1]] if node[0] == "s" else leaves[node[1]]

    def children(node):
        if node[0] == "s":
            i = node[1]
            return (("s", i + 1) if i + 1 < depth else None), ("l", i)
        return None, None

    # Level order with None for each missing child, the same shape as the other trees.
    root_node = ("s", 0)
    out = [value(root_node)]
    queue = [root_node]
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        for child in children(node):
            if child is None:
                out.append(None)
            else:
                out.append(value(child))
                queue.append(child)
    return {"root": out}
