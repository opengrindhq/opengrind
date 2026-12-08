"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
A tree is its values in level order, with None for a missing child. The expected outputs are computed by
the build, never written here."""

N = 10_000


def random_complete(rng):
    # A complete tree of 10,000 nodes with values across the whole 32-bit range, so sums overflow 32 bits.
    return {"root": [rng.int(-2147483648, 2147483647) for _ in range(N)]}


def skewed_chain(rng):
    # Every node has only a right child: 10,000 levels with one node each.
    values = [rng.int(-1000, 1000) for _ in range(N)]
    root = []
    for v in values:
        root += [v, None]
    root.pop()
    return {"root": root}
