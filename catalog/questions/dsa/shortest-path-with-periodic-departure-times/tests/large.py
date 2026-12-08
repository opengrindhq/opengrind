# Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
# the arguments by name. Expected outputs are computed by the build, never written here.

N = 100_000


def random_graph(rng):
    seen = set()
    edges = []
    while len(edges) < 200_000:
        u = rng.int(0, N - 1)
        v = rng.int(0, N - 1)
        if u == v:
            continue
        key = (min(u, v), max(u, v))
        if key in seen:
            continue
        seen.add(key)
        edges.append([u, v, rng.int(1, 10_000)])
    periods = [rng.int(1, 10_000) for _ in range(N)]
    return {"n": N, "edges": edges, "periods": periods, "src": 0, "des": N - 1}


def random_chain(rng):
    # One long path through all junctions, in shuffled order, with random roads and periods.
    order = list(range(N))
    rng.shuffle(order)
    edges = [[order[i], order[i + 1], rng.int(1, 10_000)] for i in range(N - 1)]
    periods = [rng.int(1, 10_000) for _ in range(N)]
    return {"n": N, "edges": edges, "periods": periods, "src": order[0], "des": order[N - 1]}


def shuffled_chain(rng):
    # Every road and every period at the limit: the answer is the largest possible for a path.
    order = list(range(N))
    rng.shuffle(order)
    edges = [[order[i], order[i + 1], 10_000] for i in range(N - 1)]
    rng.shuffle(edges)
    periods = [10_000] * N
    return {"n": N, "edges": edges, "periods": periods, "src": order[0], "des": order[N - 1]}
