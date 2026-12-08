"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 10000


def _level_order(nodes):
    # Insert the values one at a time, then write the tree out level by level, with null for a missing child.
    left, right = {}, {}
    root = nodes[0]
    for value in nodes[1:]:
        node = root
        while True:
            if value < node:
                if node in left:
                    node = left[node]
                else:
                    left[node] = value
                    break
            else:
                if node in right:
                    node = right[node]
                else:
                    right[node] = value
                    break
    out = [root]
    queue = [root]
    i = 0
    while i < len(queue):
        node = queue[i]
        i += 1
        for child in (left.get(node), right.get(node)):
            out.append(child)
            if child is not None:
                queue.append(child)
    while out[-1] is None:
        out.pop()
    return out


def random_tree(rng):
    pool = list(range(-20000, 20001))
    rng.shuffle(pool)
    return {"root": _level_order(pool[:N]), "val": pool[N]}


def right_chain(rng):
    values = sorted(rng.sample(list(range(-20000, 20000)), N))
    root = []
    for value in values:
        root.append(value)
        root.append(None)
    root.pop()
    return {"root": root, "val": 20000}
