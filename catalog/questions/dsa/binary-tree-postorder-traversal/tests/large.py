"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100
LOW, HIGH = -100, 100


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


def random_tree(rng):
    kids = _random_shape(rng, N)
    vals = [rng.int(LOW, HIGH) for _ in range(N)]
    return {"root": _serialize(vals, kids)}


def left_chain(rng):
    # Every node has only a left child: the deepest possible tree at this size.
    kids = [[i + 1 if i + 1 < N else None, None] for i in range(N)]
    vals = [rng.int(LOW, HIGH) for _ in range(N)]
    return {"root": _serialize(vals, kids)}


def full_tree(rng):
    # A complete tree with every slot filled up to 100 nodes, and both extremes of the value range near the top.
    kids = [[2 * i + 1 if 2 * i + 1 < N else None, 2 * i + 2 if 2 * i + 2 < N else None] for i in range(N)]
    vals = [rng.int(LOW, HIGH) for _ in range(N)]
    vals[0] = HIGH
    vals[1] = LOW
    return {"root": _serialize(vals, kids)}
