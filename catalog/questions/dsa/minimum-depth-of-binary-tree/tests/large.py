"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Trees are given in level order, with null for a missing child. The expected answers are computed by the build."""

N = 100_000


def long_chain(rng):
    # Every node has one child on the right, so the single leaf sits at the bottom of a 100,000-node chain.
    values = [rng.int(-1000, 1000) for _ in range(N)]
    out = []
    for v in values:
        out.append(v)
        out.append(None)
    out.pop()
    return {"root": out}


def complete_tree(rng):
    # Filled level by level with no gaps; values sit at both limits.
    return {"root": [-1000 if i % 2 else 1000 for i in range(N)]}


def random_shape(rng):
    # Each placed node gets a left and a right slot, each filled with probability 2/3, until 60,000 nodes are placed.
    target = 60_000
    out = [rng.int(-1000, 1000)]
    parents = [0]
    placed = 1
    head = 0
    while placed < target and head < len(parents):
        parent = parents[head]
        head += 1
        for _ in range(2):
            if placed < target and rng.int(0, 2) > 0:
                out.append(rng.int(-1000, 1000))
                parents.append(len(out) - 1)
                placed += 1
            else:
                out.append(None)
    while out and out[-1] is None:
        out.pop()
    return {"root": out}
