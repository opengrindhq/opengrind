# Generators for the large tests. Each takes the harness rng and returns the arguments by name.

N = 100_000


def random_tree(rng):
    edges = [[rng.int(0, i - 1), i] for i in range(1, N)]
    battles = [rng.int(0, N - 1) for _ in range(N)]
    return {"n": N, "edges": edges, "battles": battles}


def chain_visits(rng):
    # A long path, with the edges listed in shuffled order. Each leg crosses the whole path.
    edges = [[i, i + 1] for i in range(N - 1)]
    rng.shuffle(edges)
    battles = [N - 1 if k % 2 == 0 else 0 for k in range(N)]
    return {"n": N, "edges": edges, "battles": battles}
