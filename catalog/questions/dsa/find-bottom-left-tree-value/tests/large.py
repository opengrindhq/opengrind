"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. A tree is its level order: null marks a missing child, trailing nulls are dropped.
Expected outputs are computed by the build, never written here."""

N = 10_000


def random_tree(rng):
    # Each child slot is filled with a 75% chance, until N nodes exist. The root is always filled.
    out = []
    count = 0
    pending = 1
    i = 0
    while i < pending:
        if i == 0 or (count < N and rng.int(1, 100) <= 75):
            out.append(rng.int(-1000, 1000))
            count += 1
            pending += 2
        else:
            out.append(None)
        i += 1
    while out and out[-1] is None:
        out.pop()
    return {"root": out}


def skewed_chain(rng):
    # A chain of N nodes, every node with a single left child.
    values = [rng.int(-1000, 1000) for _ in range(N)]
    out = [values[0]]
    for v in values[1:]:
        out.append(v)
        out.append(None)
    while out and out[-1] is None:
        out.pop()
    return {"root": out}


def balanced_large(rng):
    # A complete tree of N nodes: the level order has no gaps.
    return {"root": [rng.int(-10000, 10000) for _ in range(N)]}
