"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The tree is written in level order, with null for a missing child, as the other tests are."""

N = 10_000


def _level_order(values, left, right):
    # Visit children in the order they were queued, writing null for each missing child.
    out = [values[0]]
    queue = [0]
    pos = 0
    while pos < len(queue):
        node = queue[pos]
        pos += 1
        for child in (left[node], right[node]):
            if child is None:
                out.append(None)
            else:
                out.append(values[child])
                queue.append(child)
    while out and out[-1] is None:
        out.pop()
    return out


def deep_chain(rng):
    # Every node has only a left child, so the tree is one long chain 10,000 nodes deep.
    values = [rng.int(-1000, 1000) for _ in range(N)]
    left = [i + 1 if i + 1 < N else None for i in range(N)]
    right = [None] * N
    return {"root": _level_order(values, left, right)}


def random_tree(rng):
    # Each new node hangs off a random free child slot of an earlier node.
    values = [rng.int(-1000, 1000) for _ in range(N)]
    left = [None] * N
    right = [None] * N
    free = [(0, 0), (0, 1)]
    for i in range(1, N):
        k = rng.int(0, len(free) - 1)
        parent, side = free[k]
        free[k] = free[-1]
        free.pop()
        if side == 0:
            left[parent] = i
        else:
            right[parent] = i
        free.append((i, 0))
        free.append((i, 1))
    return {"root": _level_order(values, left, right)}


def complete_tree(rng):
    # Filled level by level, so the level order is just the values in order, with no gaps.
    return {"root": [rng.int(-1000, 1000) for _ in range(N)]}
