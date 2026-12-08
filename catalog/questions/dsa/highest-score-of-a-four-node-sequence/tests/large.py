"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 50_000
MAX_SCORE = 100_000_000


def random_graph(rng):
    edges = []
    seen = set()
    while len(edges) < N:
        a = rng.int(0, N - 1)
        b = rng.int(0, N - 1)
        key = (min(a, b), max(a, b))
        if a == b or key in seen:
            continue
        seen.add(key)
        edges.append([a, b])
    return {"scores": [rng.int(1, MAX_SCORE) for _ in range(N)], "edges": edges}


def hub_star(rng):
    # Node 0 is joined to everyone else, and one extra edge closes a triangle next to the hub.
    edges = [[0, i] for i in range(1, N)] + [[1, 2]]
    return {"scores": [rng.int(1, MAX_SCORE) for _ in range(N)], "edges": edges}


def long_path(rng):
    edges = [[i, i + 1] for i in range(N - 1)]
    return {"scores": [rng.int(1, MAX_SCORE) for _ in range(N)], "edges": edges}
