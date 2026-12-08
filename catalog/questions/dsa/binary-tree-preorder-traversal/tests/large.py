"""Generators for the large tests, at the constraint limit of 100 nodes. Each takes the harness's seeded `rng` and
returns the arguments by name. Trees are given in level order, with null for a missing child. The expected answers
are computed by the build."""

N = 100


def long_chain(rng):
    # Every node has one child on the right: a single chain of 100 nodes.
    out = []
    for _ in range(N):
        out.append(rng.int(-100, 100))
        out.append(None)
    out.pop()
    return {"root": out}


def random_shape(rng):
    # Each placed node gets a left and a right slot, each filled with probability 2/3, until 100 nodes are placed.
    out = [rng.int(-100, 100)]
    parents = [0]
    placed = 1
    head = 0
    while placed < N and head < len(parents):
        head += 1
        for _ in range(2):
            if placed < N and rng.int(0, 2) > 0:
                out.append(rng.int(-100, 100))
                parents.append(len(out) - 1)
                placed += 1
            else:
                out.append(None)
    while out and out[-1] is None:
        out.pop()
    return {"root": out}
