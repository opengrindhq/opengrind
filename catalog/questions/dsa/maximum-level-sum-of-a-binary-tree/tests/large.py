"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Trees are written in level order, with null for a missing child of a present node.
Expected outputs are computed by the build, never written here."""

N = 10_000


def random_tree(rng):
    # Each present node gets each child with a two-in-three chance, until the tree has N nodes.
    out = [rng.int(-100_000, 100_000)]
    pending = [0]
    count = 1
    head = 0
    while head < len(pending):
        for _ in range(2):
            if count < N and rng.int(0, 2) > 0:
                out.append(rng.int(-100_000, 100_000))
                pending.append(len(out) - 1)
                count += 1
            else:
                out.append(None)
        head += 1
    while out[-1] is None:
        out.pop()
    return {"root": out}


def chain_tree(rng):
    # One long right-leaning branch: N nodes, each one the only child of the node above it.
    out = [rng.int(-100_000, 100_000)]
    for _ in range(N - 1):
        out.append(None)
        out.append(rng.int(-100_000, 100_000))
    return {"root": out}


def full_tree(rng):
    # A complete tree of N nodes, every value at the limit: the largest level sums possible.
    return {"root": [100_000] * N}
