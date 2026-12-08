"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 2000


def chain(rng):
    # One path through every node: the deepest search the limits allow.
    return {"n": N, "edges": [[i, i + 1] for i in range(N - 1)]}


def random_graph(rng):
    # Random links between distinct nodes with no repeats: a mix of loops and groups.
    seen = set()
    edges = []
    while len(edges) < 5000:
        a = rng.int(0, N - 2)
        b = rng.int(a + 1, N - 1)
        if (a, b) not in seen:
            seen.add((a, b))
            edges.append([a, b])
    return {"n": N, "edges": edges}


def many_pairs(rng):
    # Nodes linked only in pairs: 1000 groups.
    return {"n": N, "edges": [[2 * i, 2 * i + 1] for i in range(N // 2)]}
