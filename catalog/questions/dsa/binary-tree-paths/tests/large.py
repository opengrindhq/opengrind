"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The tree is written in level order, with null for a missing child, as the other tests are."""

N = 100


def _level_order(values, children):
    out = [values[0]]
    row = [children[0][0], children[0][1]]
    while row:
        for c in row:
            out.append(None if c is None else values[c])
        nxt = []
        for c in row:
            if c is not None:
                nxt.extend(children[c])
        row = nxt
    while out and out[-1] is None:
        out.pop()
    return out


def random_tree(rng):
    # Each new node hangs off a random free child slot of an earlier node.
    values = [rng.int(-100, 100) for _ in range(N)]
    children = [[None, None] for _ in range(N)]
    free = [(0, 0), (0, 1)]
    for i in range(1, N):
        k = rng.int(0, len(free) - 1)
        parent, side = free[k]
        free[k] = free[-1]
        free.pop()
        children[parent][side] = i
        free.append((i, 0))
        free.append((i, 1))
    return {"root": _level_order(values, children)}


def balanced_tree(rng):
    # A full tree filled level by level: every level is complete before the next starts.
    values = [rng.int(-100, 100) for _ in range(N)]
    children = []
    for i in range(N):
        left = 2 * i + 1 if 2 * i + 1 < N else None
        right = 2 * i + 2 if 2 * i + 2 < N else None
        children.append([left, right])
    return {"root": _level_order(values, children)}


def deep_chain(rng):
    # One long route: each node has a single child, so the only path runs the full height.
    values = [rng.int(-100, 100) for _ in range(N)]
    children = [[i + 1 if i + 1 < N else None, None] for i in range(N)]
    return {"root": _level_order(values, children)}
