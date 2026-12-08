"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 15


def _dag(rng, percent):
    # Every arrow goes from a node to a higher one, so the graph has no cycles.
    graph = []
    for i in range(N):
        targets = [j for j in range(i + 1, N) if rng.int(1, 100) <= percent]
        rng.shuffle(targets)
        graph.append(targets)
    return {"graph": graph}


def chain_of_15(rng):
    return {"graph": [[i + 1] for i in range(N - 1)] + [[]]}


def random_dense(rng):
    return _dag(rng, 85)


def complete_15(rng):
    return {"graph": [list(range(i + 1, N)) for i in range(N)]}
