"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

LOW = -10000
HIGH = 10000


def _random_shape(rng, n):
    # Attach each new node to a random free child slot, so the shape comes out irregular.
    kids = [[None, None] for _ in range(n)]
    free = [(0, 0), (0, 1)]
    for i in range(1, n):
        k = rng.int(0, len(free) - 1)
        parent, side = free[k]
        free[k] = free[-1]
        free.pop()
        kids[parent][side] = i
        free.append((i, 0))
        free.append((i, 1))
    return kids


def _serialize(vals, kids):
    # Level order: the root, then the two child slots of each node in queue order, nulls for missing
    # children, trailing nulls dropped.
    out = [vals[0]]
    queue = [0]
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        for side in (0, 1):
            child = kids[node][side]
            if child is None:
                out.append(None)
            else:
                out.append(vals[child])
                queue.append(child)
    while out and out[-1] is None:
        out.pop()
    return out


def big_true(rng):
    # The sub-tree is hung under a random node of the big tree, so it appears there exactly.
    r_kids = _random_shape(rng, 1000)
    r_vals = [rng.int(LOW, HIGH) for _ in range(1000)]
    s_kids = _random_shape(rng, 1000)
    s_vals = [rng.int(LOW, HIGH) for _ in range(1000)]
    attach = rng.int(0, 999)
    r_kids[attach][0] = 1000
    kids = r_kids + [[None if c is None else c + 1000 for c in pair] for pair in s_kids]
    vals = r_vals + s_vals
    return {"root": _serialize(vals, kids), "sub_root": _serialize(s_vals, s_kids)}


def big_false(rng):
    # Two unrelated random trees at the size limits.
    kids = _random_shape(rng, 2000)
    vals = [rng.int(LOW, HIGH) for _ in range(2000)]
    s_kids = _random_shape(rng, 1000)
    s_vals = [rng.int(LOW, HIGH) for _ in range(1000)]
    return {"root": _serialize(vals, kids), "sub_root": _serialize(s_vals, s_kids)}
