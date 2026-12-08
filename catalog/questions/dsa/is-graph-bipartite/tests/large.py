"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100
HALF = 50


def _adjacency(edges):
    # Links go both ways; each list is sorted, and no link is listed twice.
    adj = [[] for _ in range(N)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    return [sorted(a) for a in adj]


def _split_links(rng):
    # Random links only between the two halves, so the graph is bipartite by construction.
    edges = set()
    for u in range(HALF):
        for v in range(HALF, N):
            if rng.int(1, 100) <= 8:
                edges.add((u, v))
    return edges


def large_bipartite(rng):
    return {"graph": _adjacency(sorted(_split_links(rng)))}


def large_odd(rng):
    # The same kind of graph, plus three links among nodes 0, 1 and 2, which closes an odd ring.
    edges = _split_links(rng) | {(0, 1), (1, 2), (0, 2)}
    return {"graph": _adjacency(sorted(edges))}


def large_complete(rng):
    return {"graph": _adjacency([(u, v) for u in range(N) for v in range(u + 1, N)])}
