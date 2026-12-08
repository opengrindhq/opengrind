"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
A tree is written in level order the way every tree test is written: each present node takes two slots,
left then right, in the order the nodes appear, and a missing child is null."""

LIMIT = 2000


def _serialize(root):
    out, queue, front = [], [root], 0
    while front < len(queue):
        node = queue[front]
        front += 1
        if node is None:
            out.append(None)
            continue
        out.append(node[0])
        queue.append(node[1])
        queue.append(node[2])
    while out and out[-1] is None:
        out.pop()
    return out


def _random_tree(rng, count):
    # Each new node goes under a random node that still has a free side.
    root = [rng.int(-10_000, 10_000), None, None]
    nodes = [root]
    while len(nodes) < count:
        parent = nodes[rng.int(0, len(nodes) - 1)]
        child = [rng.int(-10_000, 10_000), None, None]
        if parent[1] is None and (parent[2] is not None or rng.int(0, 1) == 0):
            parent[1] = child
        elif parent[2] is None:
            parent[2] = child
        else:
            continue
        nodes.append(child)
    return root


def _chain(rng, count, left):
    # A straight line of nodes, all leaning the same way.
    root = [rng.int(-10_000, 10_000), None, None]
    node = root
    for _ in range(count - 1):
        child = [rng.int(-10_000, 10_000), None, None]
        if left:
            node[1] = child
        else:
            node[2] = child
        node = child
    return root


def random_pair(rng):
    return {"root1": _serialize(_random_tree(rng, LIMIT)), "root2": _serialize(_random_tree(rng, LIMIT))}


def chain_pair(rng):
    return {"root1": _serialize(_chain(rng, LIMIT, True)), "root2": _serialize(_chain(rng, LIMIT, False))}
