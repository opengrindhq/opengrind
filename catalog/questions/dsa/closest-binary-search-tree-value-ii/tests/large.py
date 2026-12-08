"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 10000


def _balanced(vals):
    # A complete tree stored by position: the in-order walk visits the sorted values in order.
    n = len(vals)
    arr = [None] * n
    rank = iter(vals)

    def fill(p):
        if p >= n:
            return
        fill(2 * p + 1)
        arr[p] = next(rank)
        fill(2 * p + 2)

    fill(0)
    return arr


def _values(rng):
    # Every value is a multiple of 3 and every target is 1 more than one, so two values can never tie for the cut-off.
    return sorted(3 * x for x in rng.sample(range(0, 333_333_334), N))


def _target(rng):
    return 3 * rng.int(0, 333_333_333) + 1


def balanced_tree(rng):
    return {"root": _balanced(_values(rng)), "target": _target(rng), "k": rng.int(1, 50)}


def skewed_tree(rng):
    # A right-leaning chain: each node's left child is missing, so the tree is one long line.
    vals = _values(rng)
    root = []
    for i, v in enumerate(vals):
        root.append(v)
        if i < N - 1:
            root.append(None)
    return {"root": root, "target": _target(rng), "k": rng.int(1, 50)}
