# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000
Q = 100_000


def random_tree(rng):
    edges = []
    for i in range(1, N):
        edges.append([rng.int(0, i - 1), i, rng.int(0, 10_000)])
    rng.shuffle(edges)
    queries = []
    for _ in range(Q):
        if rng.int(0, 1) == 0:
            e = edges[rng.int(0, len(edges) - 1)]
            queries.append([1, e[0], e[1], rng.int(0, 10_000)])
        else:
            queries.append([2, rng.int(0, N - 1), rng.int(0, N - 1), 0])
    return {'n': N, 'edges': edges, 'queries': queries}


def path_tree(rng):
    # One chain through all the nodes, so the tree is as deep as it can be.
    edges = []
    for i in range(1, N):
        edges.append([i - 1, i, rng.int(0, 10_000)])
    rng.shuffle(edges)
    queries = []
    for _ in range(Q):
        if rng.int(0, 2) == 0:
            e = edges[rng.int(0, len(edges) - 1)]
            queries.append([1, e[0], e[1], rng.int(0, 10_000)])
        else:
            queries.append([2, rng.int(0, N - 1), rng.int(0, N - 1), 0])
    return {'n': N, 'edges': edges, 'queries': queries}


def star_full(rng):
    # Every edge at the weight limit, and every query asks a distance between two leaves.
    edges = [[0, i, 10_000] for i in range(1, N)]
    rng.shuffle(edges)
    queries = []
    for _ in range(Q):
        queries.append([2, rng.int(1, N - 1), rng.int(1, N - 1), 0])
    return {'n': N, 'edges': edges, 'queries': queries}
