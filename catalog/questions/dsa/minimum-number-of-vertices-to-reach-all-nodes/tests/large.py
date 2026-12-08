"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def random_forest(rng):
    # Each node after the first has a link from an earlier node about 70% of the time. Nodes with no
    # link into them are the starts, so there are many answers.
    edges = []
    for i in range(1, N):
        if rng.int(0, 99) < 70:
            edges.append([rng.int(0, i - 1), i])
    rng.shuffle(edges)
    return {"n": N, "edges": edges}


def long_path(rng):
    # One path through every node: the only start is node 0, and the links run a very long way.
    edges = [[i, i + 1] for i in range(N - 1)]
    rng.shuffle(edges)
    return {"n": N, "edges": edges}


def even_pairs(rng):
    # Disjoint pairs of nodes: every even node is a start.
    edges = [[i, i + 1] for i in range(0, N - 1, 2)]
    rng.shuffle(edges)
    return {"n": N, "edges": edges}
