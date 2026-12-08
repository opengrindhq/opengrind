"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def balanced(rng):
    # Level order of a balanced tree: each value is the middle of its range, so inserting in this order
    # builds a tree whose subtrees differ in size by at most one.
    order = []
    queue = [(1, N)]
    i = 0
    while i < len(queue):
        lo, hi = queue[i]
        i += 1
        if lo > hi:
            continue
        mid = (lo + hi) // 2
        order.append(mid)
        queue.append((lo, mid - 1))
        queue.append((mid + 1, hi))
    return {"nums": order}


def random_order(rng):
    values = list(range(1, N + 1))
    rng.shuffle(values)
    return {"nums": values}


def ascending(rng):
    return {"nums": list(range(1, N + 1))}
