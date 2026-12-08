"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 10_000


def random_tree(rng):
    # Random shape and values, written in level order with null gaps.
    vals = [rng.int(-10_000, 10_000) for _ in range(N)]
    out = [vals[0]]
    made = 1
    k = 0
    while k < made:
        left = None
        right = None
        if made < N:
            left = vals[made]
            made += 1
        if made < N and rng.int(0, 1) == 1:
            right = vals[made]
            made += 1
        out.append(left)
        out.append(right)
        k += 1
    while out[-1] is None:
        out.pop()
    return {"root": out}


def chain_row(rng):
    # One left chain of 10,000 nodes: the deepest shape allowed.
    vals = [rng.int(-10_000, 10_000) for _ in range(N)]
    out = [vals[0]]
    for i in range(1, N):
        out.append(vals[i])
        out.append(None)
    while out[-1] is None:
        out.pop()
    return {"root": out}


def full_row(rng):
    # A complete tree of 10,000 nodes, every value at the limit: the largest answer.
    return {"root": [10_000] * N}
