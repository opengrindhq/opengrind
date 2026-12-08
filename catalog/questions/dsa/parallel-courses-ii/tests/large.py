"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 15


def dense_random(rng):
    # A random order of the courses; each earlier one is a prerequisite of a later one about a quarter of the time.
    order = list(range(1, N + 1))
    rng.shuffle(order)
    relations = []
    for i in range(N):
        for j in range(i + 1, N):
            if rng.int(1, 100) <= 25:
                relations.append([order[i], order[j]])
    return {"n": N, "relations": relations, "k": rng.int(2, 6)}


def sparse_random(rng):
    # The same kind of graph with few prerequisites, and a limit of three courses a semester.
    order = list(range(1, N + 1))
    rng.shuffle(order)
    relations = []
    for i in range(N):
        for j in range(i + 1, N):
            if rng.int(1, 100) <= 8:
                relations.append([order[i], order[j]])
    return {"n": N, "relations": relations, "k": 3}


def open_term(rng):
    # Fifteen courses with no prerequisites and a limit of five a semester.
    return {"n": N, "relations": [], "k": 5}
