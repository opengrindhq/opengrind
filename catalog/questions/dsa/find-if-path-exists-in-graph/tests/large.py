"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

LIMIT = 200_000


def chain_reversed(rng):
    # One long path from vertex 0 to the last vertex. The edges are listed from the far end back, and each
    # edge's ends are shuffled, so every pass over the edge list only reaches one more vertex.
    edges = []
    for i in range(LIMIT - 2, -1, -1):
        if rng.int(0, 1) == 0:
            edges.append([i, i + 1])
        else:
            edges.append([i + 1, i])
    return {"n": LIMIT, "edges": edges, "source": 0, "destination": LIMIT - 1}


def random_graph(rng):
    edges = []
    used = set()
    while len(edges) < LIMIT:
        u = rng.int(0, LIMIT - 1)
        v = rng.int(0, LIMIT - 1)
        if u == v or (min(u, v), max(u, v)) in used:
            continue
        used.add((min(u, v), max(u, v)))
        edges.append([u, v])
    source = rng.int(0, LIMIT - 1)
    destination = rng.int(0, LIMIT - 1)
    return {"n": LIMIT, "edges": edges, "source": source, "destination": destination}
