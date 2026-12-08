"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 10_000


def path_graph(rng):
    adj = [[] for _ in range(N)]
    for i in range(N - 1):
        adj[i].append(i + 1)
        adj[i + 1].append(i)
    return {"adj": adj}


def ring_graph(rng):
    adj = [[] for _ in range(N)]
    for i in range(N):
        j = (i + 1) % N
        adj[i].append(j)
        adj[j].append(i)
    return {"adj": adj}


def random_tree(rng):
    adj = [[] for _ in range(N)]
    for i in range(1, N):
        p = rng.int(0, i - 1)
        adj[i].append(p)
        adj[p].append(i)
    return {"adj": adj}


def tree_plus_edge(rng):
    adj = [[] for _ in range(N)]
    edges = set()
    for i in range(1, N):
        p = rng.int(0, i - 1)
        adj[i].append(p)
        adj[p].append(i)
        edges.add((p, i))
    while True:
        u = rng.int(0, N - 1)
        v = rng.int(0, N - 1)
        if u == v or (min(u, v), max(u, v)) in edges:
            continue
        break
    adj[u].append(v)
    adj[v].append(u)
    return {"adj": adj}
