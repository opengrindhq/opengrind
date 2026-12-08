"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def left_chain(rng):
    # Each node is the left child of the one above, so the tree is one long branch down the left.
    values = [rng.int(-100, 100) for _ in range(N)]
    tree = [values[0]]
    for value in values[1:]:
        tree += [value, None]
    while tree[-1] is None:
        tree.pop()
    return {"root": tree}


def complete_random(rng):
    # A full tree of 100 nodes, written level by level with no gaps.
    return {"root": [rng.int(-100, 100) for _ in range(N)]}


def sparse_random(rng):
    # Each existing node has a child about two times in three, so the shape is ragged, with gaps.
    tree = [rng.int(-100, 100)]
    queue = [0]
    head = 0
    while head < len(queue):
        for _ in range(2):
            if len(tree) < 60 and rng.int(0, 2) > 0:
                queue.append(len(tree))
                tree.append(rng.int(-100, 100))
            else:
                tree.append(None)
        head += 1
    while tree[-1] is None:
        tree.pop()
    return {"root": tree}
