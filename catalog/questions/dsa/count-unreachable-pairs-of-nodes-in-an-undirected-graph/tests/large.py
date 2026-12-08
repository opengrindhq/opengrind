"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def large_all_isolated(rng):
    return {"n": 100_000, "edges": []}


def large_two_paths(rng):
    edges = []
    for i in range(49_999):
        edges.append([i, i + 1])
    for i in range(50_000, 99_999):
        edges.append([i, i + 1])
    return {"n": 100_000, "edges": edges}


def large_connected_cycle(rng):
    edges = [[i, (i + 1) % 100_000] for i in range(100_000)]
    return {"n": 100_000, "edges": edges}
