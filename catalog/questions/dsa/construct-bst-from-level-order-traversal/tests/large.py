"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_row(rng):
    # A random binary search tree of 100,000 distinct values, written out in level order.
    vals = list(range(0, 100_001))
    rng.shuffle(vals)
    vals = vals[:100_000]
    key = [vals[0]]
    left = [-1]
    right = [-1]
    for v in vals[1:]:
        cur = 0
        while True:
            if v < key[cur]:
                if left[cur] == -1:
                    left[cur] = len(key)
                    break
                cur = left[cur]
            else:
                if right[cur] == -1:
                    right[cur] = len(key)
                    break
                cur = right[cur]
        key.append(v)
        left.append(-1)
        right.append(-1)
    order = [0]
    i = 0
    while i < len(order):
        node = order[i]
        i += 1
        if left[node] != -1:
            order.append(left[node])
        if right[node] != -1:
            order.append(right[node])
    return {"level_order": [key[x] for x in order]}


def rising_chain(rng):
    # Every node has only a right child, so the level order runs from the smallest value up.
    return {"level_order": [i + 1 for i in range(100_000)]}


def falling_chain(rng):
    # Every node has only a left child, so the level order runs from the largest value down.
    return {"level_order": [100_000 - i for i in range(100_000)]}
