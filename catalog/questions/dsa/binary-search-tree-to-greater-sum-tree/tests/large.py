"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. The tree is returned in level order with null gaps. Expected outputs are computed
by the build, never written here."""


def random_tree(rng):
    # 100 distinct values from 0 to 100, inserted in a random order: a bushy tree of random shape.
    values = rng.sample(list(range(0, 101)), 100)
    left, right = {}, {}
    root = values[0]
    for v in values[1:]:
        cur = root
        while True:
            side = left if v < cur else right
            if cur in side:
                cur = side[cur]
            else:
                side[cur] = v
                break
    out = [root]
    queue = [root]
    for node in queue:
        for child in (left.get(node), right.get(node)):
            out.append(child)
            if child is not None:
                queue.append(child)
    while out[-1] is None:
        out.pop()
    return {"root": out}


def sorted_tree(rng):
    # The same 100 values inserted in increasing order: every node is a right child, one long chain.
    values = sorted(rng.sample(list(range(0, 101)), 100))
    left, right = {}, {}
    root = values[0]
    for v in values[1:]:
        cur = root
        while True:
            side = left if v < cur else right
            if cur in side:
                cur = side[cur]
            else:
                side[cur] = v
                break
    out = [root]
    queue = [root]
    for node in queue:
        for child in (left.get(node), right.get(node)):
            out.append(child)
            if child is not None:
                queue.append(child)
    while out[-1] is None:
        out.pop()
    return {"root": out}


def random_half(rng):
    # 50 distinct values from 0 to 100, inserted in a random order.
    values = rng.sample(list(range(0, 101)), 50)
    left, right = {}, {}
    root = values[0]
    for v in values[1:]:
        cur = root
        while True:
            side = left if v < cur else right
            if cur in side:
                cur = side[cur]
            else:
                side[cur] = v
                break
    out = [root]
    queue = [root]
    for node in queue:
        for child in (left.get(node), right.get(node)):
            out.append(child)
            if child is not None:
                queue.append(child)
    while out[-1] is None:
        out.pop()
    return {"root": out}
