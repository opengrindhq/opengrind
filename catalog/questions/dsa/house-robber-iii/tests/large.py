"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The tree is written in level order, with null for a missing child, as the other tests are."""

N = 10_000


def _level_order(values, children):
    # children[i] holds the node indices of node i's left and right child, or None where a child is missing.
    out = [values[0]]
    row = [0]
    while row:
        nxt = []
        for node in row:
            for child in children[node]:
                out.append(None if child is None else values[child])
                if child is not None:
                    nxt.append(child)
        row = nxt
    while out and out[-1] is None:
        out.pop()
    return out


def random_tree(rng):
    # Each new chest hangs off a random free child slot of an earlier chest.
    values = [rng.int(0, 10_000) for _ in range(N)]
    children = [[None, None] for _ in range(N)]
    free = [(0, 0), (0, 1)]
    for i in range(1, N):
        k = rng.int(0, len(free) - 1)
        free[k], free[-1] = free[-1], free[k]
        parent, side = free.pop()
        children[parent][side] = i
        free.append((i, 0))
        free.append((i, 1))
    return {"root": _level_order(values, children)}


def _complete_children():
    # A complete tree: chest i has children 2i + 1 and 2i + 2 when they exist.
    return [[2 * i + 1 if 2 * i + 1 < N else None, 2 * i + 2 if 2 * i + 2 < N else None] for i in range(N)]


def full_max(rng):
    # Every chest at the value limit: the largest possible answer, on a balanced tree.
    values = [10_000] * N
    return {"root": _level_order(values, _complete_children())}


def full_random(rng):
    # A balanced tree with random gold in each chest.
    values = [rng.int(0, 10_000) for _ in range(N)]
    return {"root": _level_order(values, _complete_children())}
