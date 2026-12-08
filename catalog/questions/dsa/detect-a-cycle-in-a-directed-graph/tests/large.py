"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 10_000


def long_line(rng):
    return {"adj": [[i + 1] for i in range(N - 1)] + [[]]}


def long_ring(rng):
    return {"adj": [[(i + 1) % N] for i in range(N)]}


def random_dag_large(rng):
    adj = [[] for _ in range(N)]
    for _ in range(N):
        a = rng.int(0, N - 2)
        b = rng.int(a + 1, N - 1)
        adj[a].append(b)
    return {"adj": adj}


def chain_with_back_edge(rng):
    n = 5_000
    adj = [[] for _ in range(n)]
    for i in range(n - 1):
        adj[i].append(i + 1)
    for _ in range(2_000):
        a = rng.int(0, n - 2)
        b = rng.int(a + 1, n - 1)
        adj[a].append(b)
    adj[n - 1].append(0)
    return {"adj": adj}
