"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def left_chain(rng):
    # Each node is one level below the one before it, so every node is the only child of its parent.
    parts = ["-" * depth + str(rng.int(1, 10**9)) for depth in range(N)]
    return {"traversal": "".join(parts)}


def random_tree(rng):
    # Each node sits at most one level below the node written just before it, under a parent that has
    # fewer than two children so far, so the walk is always a valid binary tree.
    parts = []
    kids = []  # kids[d] is how many children the latest node at depth d has so far
    prev = 0
    for i in range(N):
        if i == 0:
            depth = 0
        else:
            options = [d for d in range(1, prev + 2) if d == prev + 1 or kids[d - 1] < 2]
            depth = options[rng.int(0, len(options) - 1)]
            kids[depth - 1] += 1
        del kids[depth:]
        kids.append(0)
        prev = depth
        parts.append("-" * depth + str(rng.int(1, 10**9)))
    return {"traversal": "".join(parts)}
