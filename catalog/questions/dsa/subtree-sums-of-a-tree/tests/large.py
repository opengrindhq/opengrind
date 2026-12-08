"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def deep_chain(rng):
    # One long branch going left: the deepest possible tree for this many nodes.
    tree = [rng.int(-10_000, 10_000)]
    for _ in range(N - 1):
        tree.append(rng.int(-10_000, 10_000))
        tree.append(None)
    return {"root": tree}


def full_chain(rng):
    # Every node at the value limit, so the root's total is the largest possible sum.
    tree = [10_000]
    for _ in range(N - 1):
        tree.append(10_000)
        tree.append(None)
    return {"root": tree}


def random_tree(rng):
    # Random shape: each new node goes under a random node that still has a free side.
    n = N
    vals = [rng.int(-10_000, 10_000) for _ in range(n)]
    children = [[] for _ in range(n)]
    slots = [0]
    for i in range(1, n):
        k = rng.int(0, len(slots) - 1)
        p = slots[k]
        children[p].append(i)
        if len(children[p]) == 2:
            slots[k] = slots[-1]
            slots.pop()
        slots.append(i)
    tree = [vals[0]]
    order = [0]
    i = 0
    while i < len(order):
        kids = children[order[i]]
        tree.append(vals[kids[0]] if len(kids) > 0 else None)
        tree.append(vals[kids[1]] if len(kids) > 1 else None)
        order.extend(kids)
        i += 1
    while tree[-1] is None:
        tree.pop()
    return {"root": tree}
