"""Generators for the large tests (see catalog/schema/rng.py). Each takes the seeded rng and returns the
arguments by name. Expected answers are computed by the build, never written here."""

N = 200
LIMIT = 200


def _serialize(values, left, right, root=0):
    # Level order: each present node lists its two children, with null where a side is empty.
    out = [values[root]]
    queue = [root]
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        for child in (left[node], right[node]):
            if child == -1:
                out.append(None)
            else:
                out.append(values[child])
                queue.append(child)
    while out and out[-1] is None:
        out.pop()
    return out


def _random_tree(rng):
    # Each new node hangs under a random earlier node that still has a free side.
    values = [rng.int(0, LIMIT) for _ in range(N)]
    left = [-1] * N
    right = [-1] * N
    open_parents = [0]
    for i in range(1, N):
        k = rng.int(0, len(open_parents) - 1)
        parent = open_parents[k]
        if left[parent] == -1:
            left[parent] = i
        else:
            right[parent] = i
            open_parents[k] = open_parents[-1]
            open_parents.pop()
        open_parents.append(i)
    return _serialize(values, left, right)


def identical_pair(rng):
    # Two copies of one tree of 200 nodes: the same leaves, so the answer is true.
    tree = _random_tree(rng)
    return {"root1": tree, "root2": list(tree)}


def unrelated_pair(rng):
    # Two independent random trees of 200 nodes each.
    return {"root1": _random_tree(rng), "root2": _random_tree(rng)}
