"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def long_chain(rng):
    # A path 0 - 1 - ... - (N-1) with every value even except the root, which is 1. Every node's nearest
    # coprime ancestor is the root, found only after walking the whole path.
    nums = [1] + [2 * rng.int(1, 25) for _ in range(N - 1)]
    edges = [[i, i + 1] for i in range(N - 1)]
    return {"nums": nums, "edges": edges}


def random_tree(rng):
    # Each node hangs from a random earlier node, with random values from 1 to 50.
    nums = [rng.int(1, 50) for _ in range(N)]
    edges = [[rng.int(0, i - 1), i] for i in range(1, N)]
    return {"nums": nums, "edges": edges}


def star_fifties(rng):
    # One root with every other node as a leaf, and every value 50: no pair is coprime.
    nums = [50] * N
    edges = [[0, i] for i in range(1, N)]
    return {"nums": nums, "edges": edges}
