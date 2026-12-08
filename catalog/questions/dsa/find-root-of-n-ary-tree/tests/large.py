# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.


def random_tree(rng):
    n = 10_000
    values = list(range(1, n + 1))
    rng.shuffle(values)
    children = [[] for _ in range(n)]
    open_slots = [0]
    for i in range(1, n):
        j = rng.int(0, len(open_slots) - 1)
        p = open_slots[j]
        children[p].append(i)
        if len(children[p]) == 10:
            open_slots[j] = open_slots[-1]
            open_slots.pop()
        open_slots.append(i)
    order = list(range(n))
    rng.shuffle(order)
    encoded = []
    for k in order:
        encoded.append(values[k])
        encoded.append(len(children[k]))
        for c in children[k]:
            encoded.append(values[c])
    return {"encoded": encoded}


def chain_tree(rng):
    # Each node has one child, so the tree is one long line of 10,000 nodes.
    n = 10_000
    values = list(range(1, n + 1))
    rng.shuffle(values)
    order = list(range(n))
    rng.shuffle(order)
    encoded = []
    for k in order:
        encoded.append(values[k])
        if k + 1 < n:
            encoded.append(1)
            encoded.append(values[k + 1])
        else:
            encoded.append(0)
    return {"encoded": encoded}


def balanced_tree(rng):
    # Node k has children 10k+1 to 10k+10, so the tree is wide and shallow.
    n = 10_000
    values = list(range(1, n + 1))
    rng.shuffle(values)
    order = list(range(n))
    rng.shuffle(order)
    encoded = []
    for k in order:
        kids = [c for c in range(10 * k + 1, 10 * k + 11) if c < n]
        encoded.append(values[k])
        encoded.append(len(kids))
        for c in kids:
            encoded.append(values[c])
    return {"encoded": encoded}
