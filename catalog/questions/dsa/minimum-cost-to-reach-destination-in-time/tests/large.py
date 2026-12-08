"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name."""

N = 1000


def random_graph(rng):
    # A random tree that reaches every city, plus one more road: the most roads allowed.
    edges = [[rng.int(0, v - 1), v, rng.int(1, 1000)] for v in range(1, N)]
    a = rng.int(0, N - 1)
    b = (a + rng.int(1, N - 1)) % N
    edges.append([a, b, rng.int(1, 1000)])
    fees = [rng.int(1, 1000) for _ in range(N)]
    return {"max_time": 1000, "edges": edges, "passing_fees": fees}


def chain_path(rng):
    # One long line of cities, with a long road closing the loop. The input order is shuffled.
    edges = [[i, i + 1, 1] for i in range(N - 1)] + [[0, N - 1, 1000]]
    rng.shuffle(edges)
    fees = [rng.int(1, 1000) for _ in range(N)]
    return {"max_time": 1000, "edges": edges, "passing_fees": fees}


def dense_cities(rng):
    # Fifty cities joined by a thousand roads with short times: many trips, many ties.
    n = 50
    edges = []
    while len(edges) < 1000:
        x, y = rng.int(0, n - 1), rng.int(0, n - 1)
        if x != y:
            edges.append([x, y, rng.int(1, 4)])
    fees = [rng.int(1, 1000) for _ in range(n)]
    return {"max_time": 1000, "edges": edges, "passing_fees": fees}
