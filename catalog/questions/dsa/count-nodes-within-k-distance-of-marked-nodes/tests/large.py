N = 100_000


def random_tree(rng):
    edges = [[i, rng.int(0, i - 1)] for i in range(1, N)]
    marked = rng.sample(list(range(N)), 3)
    return {"n": N, "edges": edges, "k": 30, "marked": marked}


def path_row(rng):
    order = list(range(N))
    rng.shuffle(order)
    edges = [[order[i], order[i + 1]] for i in range(N - 1)]
    marked = rng.sample(list(range(N)), 3)
    return {"n": N, "edges": edges, "k": 60000, "marked": marked}


def many_marked(rng):
    edges = [[i, rng.int(max(0, i - 3), i - 1)] for i in range(1, N)]
    marked = rng.sample(list(range(N)), 40000)
    return {"n": N, "edges": edges, "k": 40000, "marked": marked}
