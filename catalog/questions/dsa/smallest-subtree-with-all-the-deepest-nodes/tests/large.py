"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.

Trees are level-order lists with None for a missing child, two entries per present node, trailing Nones dropped.
Node values are unique, so each tree draws its values from one shuffled sample."""

N = 500


def _to_list(vals, left, right):
    # Level order: the children of each present node are read in order, left then right.
    out = [vals[0]]
    queue = [0]
    head = 0
    while head < len(queue):
        cur = queue[head]
        head += 1
        for child in (left[cur], right[cur]):
            if child is None:
                out.append(None)
            else:
                out.append(vals[child])
                queue.append(child)
    while out and out[-1] is None:
        out.pop()
    return out


def _random_tree(rng, n):
    # Each new node hangs under a random open slot of an earlier node.
    vals = rng.sample(range(0, 501), n)
    left = [None] * n
    right = [None] * n
    free = [(0, 0), (0, 1)]
    for node in range(1, n):
        parent, side = free.pop(rng.int(0, len(free) - 1))
        if side == 0:
            left[parent] = node
        else:
            right[parent] = node
        free.append((node, 0))
        free.append((node, 1))
    return _to_list(vals, left, right)


def random_small(rng):
    return {"root": _random_tree(rng, 15)}


def random_medium(rng):
    return {"root": _random_tree(rng, 120)}


def random_500(rng):
    return {"root": _random_tree(rng, N)}


def zigzag_500(rng):
    # A chain of 500 nodes that turns left, then right, at every step.
    vals = rng.sample(range(0, 501), N)
    left = [None] * N
    right = [None] * N
    for i in range(N - 1):
        if i % 2 == 0:
            left[i] = i + 1
        else:
            right[i] = i + 1
    return {"root": _to_list(vals, left, right)}


def complete_500(rng):
    # A complete tree of 500 nodes: every level is full except the last.
    vals = rng.sample(range(0, 501), N)
    left = [2 * i + 1 if 2 * i + 1 < N else None for i in range(N)]
    right = [2 * i + 2 if 2 * i + 2 < N else None for i in range(N)]
    return {"root": _to_list(vals, left, right)}
