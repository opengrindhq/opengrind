N = 1000


def random_tree(rng):
    values = []
    seen = set()
    while len(values) < N:
        v = rng.int(-1_000_000_000, 1_000_000_000)
        if v not in seen:
            seen.add(v)
            values.append(v)
    parents = [-1] + [rng.int(0, i - 1) for i in range(1, N)]
    queries = [[rng.int(0, N - 1), rng.int(1, N)] for _ in range(1000)]
    return {"values": values, "parents": parents, "queries": queries}


def deep_chain(rng):
    values = [i * 1_000 - 500_000 for i in range(N)]
    rng.shuffle(values)
    parents = [-1] + [i - 1 for i in range(1, N)]
    queries = [[rng.int(0, N - 1), rng.int(1, N)] for _ in range(1000)]
    return {"values": values, "parents": parents, "queries": queries}


def value_extremes(rng):
    values = [-1_000_000_000, 1_000_000_000] + [-1_000_000_000 + i * 2_000_000 for i in range(1, N - 1)]
    rng.shuffle(values)
    parents = [-1] + [rng.int(0, i - 1) for i in range(1, N)]
    queries = [[rng.int(0, N - 1), rng.int(1, N)] for _ in range(1000)]
    return {"values": values, "parents": parents, "queries": queries}
