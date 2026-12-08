N = 10000
M = 10000
Q = 10000


def _queries(rng, n, count):
    out = []
    seen = set()
    while len(out) < count:
        a = rng.int(0, n - 1)
        b = rng.int(0, n - 1)
        c = rng.int(0, n - 1)
        d = rng.int(0, n - 1)
        if a == b or (a, b, c, d) in seen:
            continue
        seen.add((a, b, c, d))
        out.append([a, b, c, d])
    return out


def random_graph(rng):
    # A random tree on all nodes, plus random extra edges up to the limit.
    edges = []
    seen = set()
    for i in range(1, N):
        p = rng.int(0, i - 1)
        edges.append([p, i])
        seen.add((p, i))
    while len(edges) < M:
        u = rng.int(0, N - 1)
        v = rng.int(0, N - 1)
        key = (min(u, v), max(u, v))
        if u == v or key in seen:
            continue
        seen.add(key)
        edges.append([u, v])
    rng.shuffle(edges)
    return {"n": N, "edges": edges, "queries": _queries(rng, N, Q)}


def long_path(rng):
    # A single path from 0 to N-1 with random edge directions: every edge starts as a bridge.
    edges = []
    for i in range(N - 1):
        if rng.int(0, 1) == 0:
            edges.append([i, i + 1])
        else:
            edges.append([i + 1, i])
    return {"n": N, "edges": edges, "queries": _queries(rng, N, Q)}


def ring_and_tail(rng):
    # A ring on the first half of the nodes, with a path running on from it through the second half.
    half = N // 2
    edges = [[i, (i + 1) % half] for i in range(half)]
    edges += [[i - 1, i] for i in range(half, N)]
    rng.shuffle(edges)
    return {"n": N, "edges": edges, "queries": _queries(rng, N, Q)}
