"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 10_000


def random_complete(rng):
    # A complete tree in level order: every level is full, so there are no gaps.
    return {"root": [rng.int(-100_000, 100_000) for _ in range(N)]}


def chain(rng):
    # One long chain leaning right: each node has a missing left child, written as a gap.
    values = [rng.int(-100_000, 100_000) for _ in range(N)]
    root = []
    for v in values:
        root.extend([v, None])
    root.pop()
    return {"root": root}


def all_negative_complete(rng):
    # Every node at the lower limit, in a complete tree.
    return {"root": [-100_000] * N}
