"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LOW, HIGH = -1_000_000_000, 1_000_000_000


def _distinct(rng, count):
    # Values must be different, so keep drawing until there are enough of them.
    seen = set()
    while len(seen) < count:
        seen.add(rng.int(LOW, HIGH))
    values = list(seen)
    rng.shuffle(values)
    return values


def _level_order(left, right, values):
    # Walk the tree breadth first. None marks a missing child; trailing gaps are dropped.
    out = []
    queue = [0]
    for node in queue:
        if node is None:
            out.append(None)
        else:
            out.append(values[node])
            queue.append(left[node])
            queue.append(right[node])
    while out and out[-1] is None:
        out.pop()
    return out


def random_tree(rng):
    # Node i hangs under a random earlier node that still has a free child slot.
    values = _distinct(rng, N)
    left = [None] * N
    right = [None] * N
    open_nodes = [0]
    for i in range(1, N):
        k = rng.int(0, len(open_nodes) - 1)
        p = open_nodes[k]
        if left[p] is None:
            left[p] = i
        else:
            right[p] = i
            open_nodes[k] = open_nodes[-1]
            open_nodes.pop()
        open_nodes.append(i)
    return {
        "root": _level_order(left, right, values),
        "a": values[rng.int(0, N - 1)],
        "b": values[rng.int(0, N - 1)],
    }


def skewed_chain(rng):
    # Every node has one child, on the left, so the tree is one long path of 100,000 nodes.
    values = _distinct(rng, N)
    out = [values[0]]
    for i in range(1, N):
        out.append(values[i])
        out.append(None)
    while out and out[-1] is None:
        out.pop()
    return {"root": out, "a": values[0], "b": values[N - 1]}


def perfect_tree(rng):
    # 65,535 nodes fill 16 levels exactly, so the list has no gaps; the answer is 30 edges.
    count = 65_535
    values = _distinct(rng, count)
    return {"root": values, "a": values[32_767], "b": values[65_534]}
