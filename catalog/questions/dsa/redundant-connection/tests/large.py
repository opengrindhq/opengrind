"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_tree_plus_edge(rng):
    # A random tree on nodes 1 to N, where each node joins an earlier one, plus one extra edge between
    # two nodes that are not yet joined. The list is shuffled.
    edges = []
    for v in range(2, N + 1):
        edges.append([rng.int(1, v - 1), v])
    present = set((a, b) for a, b in edges)
    while True:
        a = rng.int(1, N)
        b = rng.int(1, N)
        if a < b and (a, b) not in present:
            break
    edges.append([a, b])
    rng.shuffle(edges)
    return {"edges": edges}


def long_cycle(rng):
    # A path from 1 to N, closed by the last edge: one loop that runs through every node.
    return {"edges": [[i, i + 1] for i in range(1, N)] + [[1, N]]}


def hub_star(rng):
    # A star centred on node 1, with one edge at the front of the list that closes a triangle with it.
    return {"edges": [[2, 3]] + [[1, v] for v in range(2, N + 1)]}
