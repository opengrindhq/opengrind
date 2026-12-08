# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Trees are built from distinct values, so each tree has at most 10,001 nodes from the range 0 to 10,000.


def _levels(values):
    # Insert the values in the given order into a binary search tree, then list it level by level.
    key = []
    left = []
    right = []
    for v in values:
        key.append(v)
        left.append(-1)
        right.append(-1)
        if len(key) == 1:
            continue
        cur = 0
        while True:
            side = left if v < key[cur] else right
            if side[cur] == -1:
                side[cur] = len(key) - 1
                break
            cur = side[cur]
    out = [key[0]]
    queue = [0]
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        for child in (left[node], right[node]):
            if child == -1:
                out.append(-1)
            else:
                out.append(key[child])
                queue.append(child)
    return out


def _chain(values):
    # A chain where every node has only a right child, so the tree is as deep as it is long.
    out = []
    for v in values:
        out.append(v)
        out.append(-1)
    out.append(-1)
    return out


def random_pair(rng):
    first = rng.sample(list(range(10001)), 10000)
    second = rng.sample(list(range(10001)), 10000)
    return {"tree1": _levels(first), "tree2": _levels(second)}


def chain_pair(rng):
    return {"tree1": _chain(list(range(0, 10000))), "tree2": _chain(list(range(1, 10001)))}


def disjoint_evens_odds(rng):
    evens = list(range(0, 10001, 2))
    odds = list(range(1, 10000, 2))
    rng.shuffle(evens)
    rng.shuffle(odds)
    return {"tree1": _levels(evens), "tree2": _levels(odds)}
