"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here.

A tree is written level by level: each node that is present takes the next two entries as its children,
and a missing child is `None`."""

N = 100


def zigzag_path(rng):
    # One node per depth, each with a single child that hangs alternately on the left and the right.
    values = [rng.int(-100, 100) for _ in range(N)]
    tree = [values[0]]
    for k in range(N - 1):
        if k % 2 == 0:
            tree += [values[k + 1], None]
        else:
            tree += [None, values[k + 1]]
    while tree[-1] is None:
        tree.pop()
    return {"root": tree}


def dense_values(rng):
    # All 100 values in order with no gaps, so the tree is filled level by level.
    return {"root": [rng.int(-100, 100) for _ in range(N)]}


def ragged_shape(rng):
    # Each present node gets a child on each side about two times in three, until there are 100 nodes.
    tree = [rng.int(-100, 100)]
    made = 1
    i = 0
    while i < len(tree):
        if tree[i] is not None:
            for _ in range(2):
                if made < N and rng.int(0, 2) > 0:
                    tree.append(rng.int(-100, 100))
                    made += 1
                else:
                    tree.append(None)
        i += 1
    while tree[-1] is None:
        tree.pop()
    return {"root": tree}
