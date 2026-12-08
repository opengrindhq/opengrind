"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 10_000


def random_graph(rng):
    # 20,000 distinct links between random pairs of nodes, with random chances.
    seen = set()
    edges = []
    while len(edges) < 20_000:
        a = rng.int(0, N - 1)
        b = rng.int(0, N - 1)
        if a == b:
            continue
        key = (min(a, b), max(a, b))
        if key in seen:
            continue
        seen.add(key)
        edges.append([a, b])
    probs = [rng.int(1, 100) / 100 for _ in range(len(edges))]
    start = rng.int(0, N - 1)
    end = rng.int(0, N - 1)
    while end == start:
        end = rng.int(0, N - 1)
    return {"n": N, "edges": edges, "succ_prob": probs, "start_node": start, "end_node": end}


def long_chain(rng):
    # A single line of nodes from one end to the other. The links are listed from the far end back to the
    # start, so a pass over the list only moves the answer one link along.
    edges = [[i, i + 1] for i in range(N - 2, -1, -1)]
    probs = [rng.int(9_990, 10_000) / 10_000 for _ in edges]
    return {"n": N, "edges": edges, "succ_prob": probs, "start_node": 0, "end_node": N - 1}
