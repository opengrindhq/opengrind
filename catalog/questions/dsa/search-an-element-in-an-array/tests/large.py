"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000
Q = 10_000
LIM = 1_000_000_000


def sorted_random(rng):
    arr = sorted(rng.int(-LIM, LIM) for _ in range(N))
    queries = [arr[rng.int(0, N - 1)] for _ in range(Q // 2)]
    queries += [rng.int(-LIM, LIM) for _ in range(Q - Q // 2)]
    rng.shuffle(queries)
    return {"arr": arr, "queries": queries}


def extremes(rng):
    # Values run from the lowest to the highest limit, and the queries test both ends.
    arr = sorted(rng.int(-LIM, LIM) for _ in range(N))
    arr[0] = -LIM
    arr[-1] = LIM
    queries = [-LIM, LIM, LIM - 1, -LIM + 1]
    queries += [rng.int(-LIM, LIM) for _ in range(Q - 4)]
    rng.shuffle(queries)
    return {"arr": arr, "queries": queries}


def constant_row(rng):
    # Every value is the same, so a hit can come from any position.
    v = rng.int(-LIM, LIM)
    queries = [v] + [rng.int(-LIM, LIM) for _ in range(Q - 1)]
    rng.shuffle(queries)
    return {"arr": [v] * N, "queries": queries}
