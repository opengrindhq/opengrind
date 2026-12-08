"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected answers are computed by the build, never written here."""

N = 10_000
LOW, HIGH = -10**9, 10**9


def _values(rng, n):
    # Distinct values spread over the whole range, shuffled. The two extremes are always present.
    vals = [LOW + i * 200_000 + rng.int(0, 199_999) for i in range(n)]
    vals[0], vals[-1] = LOW, HIGH
    rng.shuffle(vals)
    return vals


def _chain(vals):
    # Every node has a left child and no right child: a long chain, nulls written as the level order needs.
    out = [vals[0]]
    for i in range(len(vals)):
        out.append(vals[i + 1] if i + 1 < len(vals) else None)
        out.append(None)
    while out[-1] is None:
        out.pop()
    return out


def _random_tree(rng, vals):
    # Each new node hangs under a random earlier node that still has a free child slot.
    n = len(vals)
    kids = [[] for _ in range(n)]
    free = [0]
    for i in range(1, n):
        j = rng.int(0, len(free) - 1)
        p = free[j]
        kids[p].append(i)
        if len(kids[p]) == 2:
            free[j] = free[-1]
            free.pop()
        free.append(i)
    out, queue = [vals[0]], [0]
    for p in queue:
        for side in range(2):
            if len(kids[p]) > side:
                out.append(vals[kids[p][side]])
                queue.append(kids[p][side])
            else:
                out.append(None)
    while out[-1] is None:
        out.pop()
    return out


def chain_tree(rng):
    vals = _values(rng, N)
    return {"root": _chain(vals), "nodes": rng.sample(vals, 3)}


def random_tree(rng):
    vals = _values(rng, N)
    return {"root": _random_tree(rng, vals), "nodes": rng.sample(vals, 40)}


def complete_tree(rng):
    # Level order of a full tree needs no nulls: the list is the tree.
    vals = _values(rng, N)
    return {"root": vals, "nodes": rng.sample(vals, 5)}
