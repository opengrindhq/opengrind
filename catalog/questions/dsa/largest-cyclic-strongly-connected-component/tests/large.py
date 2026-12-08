# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

def random_graph(rng):
    n = 100_000
    sources = [rng.int(0, n - 1) for _ in range(150_000)]
    targets = [rng.int(0, n - 1) for _ in range(150_000)]
    return {"n": n, "sources": sources, "targets": targets}


def big_cycle(rng):
    # One cycle through all nodes, in shuffled order, so the whole graph is a single group.
    n = 100_000
    order = list(range(n))
    rng.shuffle(order)
    sources = list(order)
    targets = order[1:] + order[:1]
    return {"n": n, "sources": sources, "targets": targets}


def layered_dag(rng):
    # Every edge goes to a later node, so no group can contain a cycle.
    n = 100_000
    sources = []
    targets = []
    for i in range(n - 1):
        sources.append(i)
        targets.append(rng.int(i + 1, min(n - 1, i + 3)))
    return {"n": n, "sources": sources, "targets": targets}
