# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected answers are computed by the build, never written here.

N = 100000


def random_graph(rng):
    # Random directed edges, self-loops and repeats allowed. Weights are 1 or 2 so the product stays small.
    edges = []
    for _ in range(150000):
        u = rng.int(0, N - 1)
        v = rng.int(0, N - 1)
        edges.append([u, v, rng.int(1, 2)])
    return {'n': N, 'edges': edges, 'src': 0, 'dest': N - 1}


def forward_dag(rng):
    # Every edge goes forward, so the graph has no cycles. Most nodes cannot reach the last one.
    edges = []
    for _ in range(150000):
        u = rng.int(0, N - 2)
        v = rng.int(u + 1, N - 1)
        edges.append([u, v, rng.int(1, 9)])
    return {'n': N, 'edges': edges, 'src': 0, 'dest': N - 1}


def unit_chain(rng):
    # One long path of weight-1 edges: the answer is 1, and a recursive walk goes 99,999 levels deep.
    return {'n': N, 'edges': [[i, i + 1, 1] for i in range(N - 1)], 'src': 0, 'dest': N - 1}
