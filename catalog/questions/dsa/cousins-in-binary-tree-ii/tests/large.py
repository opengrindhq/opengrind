"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def complete_random(rng):
    # A complete tree of 100,000 nodes, written level by level with no gaps.
    return {"root": [rng.int(1, 10_000) for _ in range(N)]}


def deep_chain(rng):
    # A chain of single left children, 100,000 nodes deep: each level holds one node, so nothing has a cousin.
    values = [rng.int(1, 10_000) for _ in range(N)]
    root = [values[0]]
    for i in range(1, N):
        root.append(values[i])
        if i < N - 1:
            root.append(None)
    return {"root": root}
