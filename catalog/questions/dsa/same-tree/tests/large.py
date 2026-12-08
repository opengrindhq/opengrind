"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100


def _random_tree(rng, n):
    # Attach each new node at a random free child slot, then write the tree in level order with nulls.
    vals = [rng.int(-10_000, 10_000) for _ in range(n)]
    children = [[None, None] for _ in range(n)]
    free = [(0, 0), (0, 1)]
    for i in range(1, n):
        parent, side = free.pop(rng.int(0, len(free) - 1))
        children[parent][side] = i
        free.append((i, 0))
        free.append((i, 1))
    out, queue = [], [0]
    while queue:
        node = queue.pop(0)
        if node is None:
            out.append(None)
        else:
            out.append(vals[node])
            queue.append(children[node][0])
            queue.append(children[node][1])
    while out and out[-1] is None:
        out.pop()
    return out


def _chain(vals):
    # A tree that only ever goes left, in level order.
    out = [vals[0]]
    for v in vals[1:]:
        out += [v, None]
    while out[-1] is None:
        out.pop()
    return out


def same_random(rng):
    out = _random_tree(rng, N)
    return {"p": out, "q": list(out)}


def changed_random(rng):
    out = _random_tree(rng, N)
    changed = list(out)
    spots = [i for i, v in enumerate(changed) if v is not None]
    i = spots[rng.int(0, len(spots) - 1)]
    changed[i] = changed[i] + 1 if changed[i] < 10_000 else changed[i] - 1
    return {"p": out, "q": changed}


def deep_chain_pair(rng):
    vals = [rng.int(-100, 100) for _ in range(N)]
    return {"p": _chain(vals), "q": _chain(vals)}


def deep_chain_changed(rng):
    vals = [rng.int(-100, 100) for _ in range(N)]
    other = list(vals)
    other[-1] += 1
    return {"p": _chain(vals), "q": _chain(other)}


def small_pair(rng):
    n = rng.int(1, 15)
    out = _random_tree(rng, n)
    if rng.int(0, 1):
        return {"p": out, "q": list(out)}
    changed = list(out)
    spots = [i for i, v in enumerate(changed) if v is not None]
    i = spots[rng.int(0, len(spots) - 1)]
    changed[i] = changed[i] + 1 if changed[i] < 10_000 else changed[i] - 1
    return {"p": out, "q": changed}
