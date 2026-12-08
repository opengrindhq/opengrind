"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""


def random_graph(rng):
    n = 100
    adj = [[0] * n for _ in range(n)]
    for i in range(n):
        for j in range(i + 1, n):
            if rng.int(0, 1):
                adj[i][j] = 1
                adj[j][i] = 1
    return {"adj": adj}


def sparse_graph(rng):
    n = 100
    adj = [[0] * n for _ in range(n)]
    for i in range(n):
        for j in range(i + 1, n):
            if rng.int(0, 9) == 0:
                adj[i][j] = 1
                adj[j][i] = 1
    return {"adj": adj}


def complete_graph(rng):
    # Every pair joined, no loops: the most triangles possible.
    n = 100
    return {"adj": [[0 if i == j else 1 for j in range(n)] for i in range(n)]}
