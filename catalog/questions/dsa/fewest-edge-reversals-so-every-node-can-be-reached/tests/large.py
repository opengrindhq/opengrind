"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_tree(rng):
    # Each node after the first hangs off a random earlier node, with the road's direction picked at random.
    edges = []
    for child in range(1, N):
        parent = rng.int(0, child - 1)
        if rng.int(0, 1) == 0:
            edges.append([parent, child])
        else:
            edges.append([child, parent])
    return {"n": N, "edges": edges}


def long_chain_away(rng):
    # A single chain where every road points from a node to the next one.
    return {"n": N, "edges": [[i, i + 1] for i in range(N - 1)]}


def zigzag_chain(rng):
    # A single chain where the directions alternate along it.
    return {"n": N, "edges": [[i, i + 1] if i % 2 == 0 else [i + 1, i] for i in range(N - 1)]}
