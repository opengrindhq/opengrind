# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 3000
M = 3000


def random_graph(rng):
    edges = []
    for _ in range(M):
        u = rng.int(0, N - 1)
        v = rng.int(0, N - 2)
        if v >= u:
            v += 1
        edges.append([u, v])
    return {"n": N, "edges": edges, "start": rng.int(0, N - 1), "target": rng.int(0, N - 1)}


def reverse_chain(rng):
    # Every edge points back toward node 0, so the walk from 0 to the last node reverses all of them.
    return {"n": N, "edges": [[i + 1, i] for i in range(N - 1)], "start": 0, "target": N - 1}


def forward_chain(rng):
    # Every edge already points the way the walk goes: no reversal is needed.
    return {"n": N, "edges": [[i, i + 1] for i in range(N - 1)], "start": 0, "target": N - 1}
