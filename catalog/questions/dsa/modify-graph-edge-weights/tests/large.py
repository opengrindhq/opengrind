"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100


def _shortest(matrix, start):
    # Plain O(n^2) Dijkstra over an adjacency matrix, where 0 means no edge.
    inf = 10 ** 18
    dist = [inf] * N
    done = [False] * N
    dist[start] = 0
    for _ in range(N):
        u = -1
        for v in range(N):
            if not done[v] and dist[v] < inf and (u == -1 or dist[v] < dist[u]):
                u = v
        if u == -1:
            break
        done[u] = True
        for v in range(N):
            if matrix[u][v] and dist[u] + matrix[u][v] < dist[v]:
                dist[v] = dist[u] + matrix[u][v]
    return dist


def complete_unknown(rng):
    # The direct edge from source 0 to destination 1 comes last, so a sweep over the unknown edges runs to the end.
    edges = [[a, b, -1] for a in range(N) for b in range(a + 1, N) if (a, b) != (0, 1)]
    rng.shuffle(edges)
    edges.append([0, 1, -1])
    return {"n": N, "edges": edges, "source": 0, "destination": 1, "target": 999_999_937}


def sparse_witness(rng):
    order = list(range(N))
    rng.shuffle(order)
    pairs = set()
    for i in range(N - 1):
        a, b = order[i], order[i + 1]
        pairs.add((min(a, b), max(a, b)))
    while len(pairs) < 3000:
        a, b = rng.int(0, N - 1), rng.int(0, N - 1)
        if a != b:
            pairs.add((min(a, b), max(a, b)))
    pairs = sorted(pairs)
    rng.shuffle(pairs)

    edges = []
    witness = [[0] * N for _ in range(N)]
    for a, b in pairs:
        if rng.int(0, 1) == 0:
            # Unknown in the input; the witness weighting is one valid fill-in.
            edges.append([a, b, -1])
            value = rng.int(1, 10_000_000)
        else:
            value = rng.int(1, 10_000_000)
            edges.append([a, b, value])
        witness[a][b] = value
        witness[b][a] = value
    # The target is the distance under the witness weights, so a valid fill-in exists.
    target = _shortest(witness, 0)[1]
    return {"n": N, "edges": edges, "source": 0, "destination": 1, "target": target}
