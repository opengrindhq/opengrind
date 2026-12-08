"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def chain_deep(rng):
    # A single path from the root down: every node is the only child of the one above it.
    return {"parent": [-1] + list(range(N - 1)), "s": "".join("ab"[rng.int(0, 1)] for _ in range(N))}


def random_tree(rng):
    return {"parent": [-1] + [rng.int(0, i - 1) for i in range(1, N)],
            "s": "".join("ab"[rng.int(0, 1)] for _ in range(N))}


def star(rng):
    # Every other node is a leaf of the root.
    return {"parent": [-1] + [0] * (N - 1), "s": "".join(chr(97 + rng.int(0, 25)) for _ in range(N))}
