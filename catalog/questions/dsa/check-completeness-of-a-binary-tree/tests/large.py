"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def complete_tree(rng):
    # 100 nodes packed level by level with no gaps, so the tree is complete.
    return {"root": [rng.int(1, 1000) for _ in range(N)]}


def gap_tree(rng):
    # 99 positions in a full-tree layout, with one position missing early on. Nodes after it on the same level
    # exist, so the tree is not complete. Children of a missing node are left out, as in the level-order form.
    missing = rng.int(1, 40)
    values = [rng.int(1, 1000) for _ in range(N - 1)]
    out = []
    queue = [0]
    for pos in queue:
        if pos < N - 1 and pos != missing:
            out.append(values[pos])
            queue.append(2 * pos + 1)
            queue.append(2 * pos + 2)
        else:
            out.append(None)
    while out and out[-1] is None:
        out.pop()
    return {"root": out}
