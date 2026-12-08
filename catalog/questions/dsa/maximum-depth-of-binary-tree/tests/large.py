"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def _value(rng):
    return rng.int(-100, 100)


def _level_order(values, kids):
    # Write the tree one level at a time; each node gets two slots, with null for a missing child.
    out = [values[0]]
    queue = [0]
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        for slot in range(2):
            if slot < len(kids[node]):
                child = kids[node][slot]
                out.append(values[child])
                queue.append(child)
            else:
                out.append(None)
    while out[-1] is None:
        out.pop()
    return out


def random_tree(rng):
    # Each new node hangs under a random earlier node that still has a free side.
    values = [_value(rng) for _ in range(N)]
    kids = [[] for _ in range(N)]
    for i in range(1, N):
        parent = rng.int(0, i - 1)
        while len(kids[parent]) == 2:
            parent = rng.int(0, i - 1)
        kids[parent].append(i)
    return {"root": _level_order(values, kids)}


def chain_tree(rng):
    # One straight chain of N nodes, so the depth is N.
    values = [_value(rng) for _ in range(N)]
    kids = [[i + 1] if i + 1 < N else [] for i in range(N)]
    return {"root": _level_order(values, kids)}


def complete_tree(rng):
    # A full tree of 8,191 nodes, seven levels deep.
    n = 8_191
    values = [_value(rng) for _ in range(n)]
    kids = [[c for c in (2 * i + 1, 2 * i + 2) if c < n] for i in range(n)]
    return {"root": _level_order(values, kids)}
