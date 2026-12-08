N = 100_000


def random_queries(rng):
    queries = []
    for _ in range(N):
        left = rng.int(1, N)
        queries.append([left, rng.int(left, N)])
    return {"n": N, "k": rng.int(30000, 36000), "queries": queries}


def full_cover(rng):
    return {"n": N, "k": N - 1, "queries": [[1, N] for _ in range(N)]}


def staircase(rng):
    queries = [[i, N] for i in range(2, N + 1)]
    queries.append([1, rng.int(1, N)])
    return {"n": N, "k": rng.int(1, 1000), "queries": queries}
