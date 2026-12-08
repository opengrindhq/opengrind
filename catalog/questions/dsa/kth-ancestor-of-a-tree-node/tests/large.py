"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the call sequence.
Expected outputs are computed by the build, never written here."""

N = 50_000
Q = 50_000


def _stream(parent, queries):
    return {"calls": ["TreeAncestor"] + ["get_kth_ancestor"] * len(queries),
            "inputs": [[N, parent]] + [[node, k] for node, k in queries]}


def deep_chain(rng):
    order = list(range(1, N))
    rng.shuffle(order)
    order = [0] + order
    parent = [-1] * N
    for i in range(1, N):
        parent[order[i]] = order[i - 1]
    # The first query asks for exactly n steps from the deepest node, which is the limit.
    queries = [(order[N - 1], N)]
    for _ in range(Q - 1):
        queries.append((rng.int(0, N - 1), rng.int(1, N)))
    return _stream(parent, queries)


def random_tree(rng):
    labels = list(range(1, N))
    rng.shuffle(labels)
    labels = [0] + labels
    parent = [-1] * N
    for i in range(1, N):
        parent[labels[i]] = labels[rng.int(0, i - 1)]
    queries = [(rng.int(0, N - 1), rng.int(1, 30)) for _ in range(Q)]
    return _stream(parent, queries)
