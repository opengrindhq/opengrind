"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_tree(rng):
    n = N
    vals = [rng.int(-10_000, 10_000) for _ in range(n)]
    out = [vals[0]]
    placed = 1
    p = 0
    while p < len(out):
        if out[p] is not None:
            for _ in range(2):
                if placed < n and rng.int(0, 2) > 0:
                    out.append(vals[placed])
                    placed += 1
                else:
                    out.append(None)
        p += 1
    while out and out[-1] is None:
        out.pop()
    return {"root": out}


def complete_tree(rng):
    # Every level full except the last, filled left to right, so there are no gaps.
    return {"root": [(i * 7919) % 20_001 - 10_000 for i in range(N)]}


def skewed_deep(rng):
    # A chain of 100,000 nodes going right: each node has a right child only.
    m = N
    out = []
    for i in range(m):
        out.append((i * 37) % 20_001 - 10_000)
        if i < m - 1:
            out.append(None)
    return {"root": out}
