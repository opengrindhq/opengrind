# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_graph(rng):
    # Labels from a small range, so the edges merge into one large component and many small ones.
    edges = [[rng.int(0, 50_000), rng.int(0, 50_000)] for _ in range(N)]
    return {"edges": edges}


def long_chain(rng):
    # One path through every node: the component spans all 100,001 nodes.
    edges = [[i, i + 1] for i in range(N)]
    rng.shuffle(edges)
    return {"edges": edges}


def many_pairs(rng):
    # Half the edges make pairs of nodes, half are loops on far-apart nodes that are ignored.
    edges = [[2 * k, 2 * k + 1] for k in range(N // 2)]
    edges += [[1_000_000_000 - k, 1_000_000_000 - k] for k in range(N // 2)]
    rng.shuffle(edges)
    return {"edges": edges}
