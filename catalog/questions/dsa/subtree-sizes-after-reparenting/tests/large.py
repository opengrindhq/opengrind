"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def long_path(rng):
    # A single path from the root down, with only two letters: most nodes have a same-letter ancestor
    # far up, so climbing for each one takes a long walk.
    parent = [-1] + [i - 1 for i in range(1, N)]
    s = "".join(chr(97 + rng.int(0, 1)) for _ in range(N))
    return {"parent": parent, "s": s}


def random_tree(rng):
    # Each node hangs from a random earlier node, with three letters.
    parent = [-1] + [rng.int(0, i - 1) for i in range(1, N)]
    s = "".join(chr(97 + rng.int(0, 2)) for _ in range(N))
    return {"parent": parent, "s": s}


def star_same(rng):
    # Every node is a leaf of the root and all letters match, so nothing ever moves.
    parent = [-1] + [0] * (N - 1)
    s = "z" * N
    return {"parent": parent, "s": s}
