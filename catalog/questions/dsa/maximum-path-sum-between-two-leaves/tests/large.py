"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 500  # the most nodes a tree can have


def _node(rng):
    return [rng.int(0, 10_000), None, None]


def _grow(rng, count, chance):
    # Breadth first: each node that exists gives its left and right slots a child with `chance` percent odds,
    # until `count` nodes exist. A node is [value, left, right].
    root = _node(rng)
    nodes = [root]
    k = 0
    while k < len(nodes):
        for side in (1, 2):
            if len(nodes) < count and rng.int(1, 100) <= chance:
                child = _node(rng)
                nodes[k][side] = child
                nodes.append(child)
        k += 1
    return root


def _encode(root):
    # Level order with null gaps: each node that exists lists its two children, missing ones as null.
    out = [root[0]]
    queue = [root]
    k = 0
    while k < len(queue):
        for child in queue[k][1:]:
            if child is None:
                out.append(None)
            else:
                out.append(child[0])
                queue.append(child)
        k += 1
    while out[-1] is None:
        out.pop()
    return out


def random_tree(rng):
    # A random shape of 500 nodes, with about 70 percent of the possible children present.
    return {"root": _encode(_grow(rng, N, 70))}


def bushy_tree(rng):
    # A nearly complete tree of 500 nodes.
    return {"root": _encode(_grow(rng, N, 97))}


def comb(rng):
    # A spine of 249 nodes going left. Each spine node has a leaf on its right, and the last spine node has two leaves.
    spine = [_node(rng) for _ in range(249)]
    for i in range(248):
        spine[i][1] = spine[i + 1]
        spine[i][2] = _node(rng)
    spine[248][1] = _node(rng)
    spine[248][2] = _node(rng)
    return {"root": _encode(spine[0])}


def zigzag(rng):
    # A path of 500 nodes that turns left, then right, all the way down to one leaf.
    path = [_node(rng) for _ in range(N)]
    for i in range(N - 1):
        path[i][1 if i % 2 == 0 else 2] = path[i + 1]
    return {"root": _encode(path[0])}
