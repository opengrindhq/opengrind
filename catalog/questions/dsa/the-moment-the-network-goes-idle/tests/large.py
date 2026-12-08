"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def long_path(rng):
    # Servers in one long line with the master at one end, so the distances reach the limit.
    edges = []
    for i in range(N - 1):
        edges.append([i + 1, i] if rng.int(0, 1) else [i, i + 1])
    patience = [0] + [rng.int(1, 100_000) for _ in range(N - 1)]
    return {"edges": edges, "patience": patience}


def random_tree(rng):
    # Each new server links to a random earlier one: a shallow tree with scrambled edge directions.
    edges = []
    for i in range(1, N):
        parent = rng.int(0, i - 1)
        edges.append([parent, i] if rng.int(0, 1) else [i, parent])
    patience = [0] + [rng.int(1, 100_000) for _ in range(N - 1)]
    return {"edges": edges, "patience": patience}


def long_path_max(rng):
    # The same long line, but every data server has the largest patience, so resends are rare.
    edges = [[i, i + 1] for i in range(N - 1)]
    patience = [0] + [100_000] * (N - 1)
    return {"edges": edges, "patience": patience}
