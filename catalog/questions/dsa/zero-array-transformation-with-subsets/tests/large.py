"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 10
Q = 1000


def small_random(rng):
    n = rng.int(1, 4)
    queries = []
    for _ in range(rng.int(1, 5)):
        left = rng.int(0, n - 1)
        queries.append([left, rng.int(left, n - 1), rng.int(1, 3)])
    return {"nums": [rng.int(0, 4) for _ in range(n)], "queries": queries}


def value_wall(rng):
    return {"nums": [1000, 1000], "queries": [[0, 1, 10] for _ in range(100)]}


def max_solvable(rng):
    queries = []
    for _ in range(Q):
        left = rng.int(0, N - 1)
        queries.append([left, rng.int(left, N - 1), rng.int(1, 10)])
    # Each position is built from a random set of the queries that cover it, so an answer exists.
    nums = []
    for j in range(N):
        order = list(range(Q))
        rng.shuffle(order)
        total = 0
        for i in order:
            left, right, val = queries[i]
            if left <= j <= right and rng.int(0, 1) == 1 and total + val <= 1000:
                total += val
        nums.append(total)
    return {"nums": nums, "queries": queries}


def max_no_answer(rng):
    # Queries never reach the last position, so the answer is -1.
    queries = []
    for _ in range(Q):
        left = rng.int(0, N - 2)
        queries.append([left, rng.int(left, N - 2), rng.int(1, 10)])
    return {"nums": [rng.int(0, 1000) for _ in range(N)], "queries": queries}


def max_dense(rng):
    queries = [[0, N - 1, rng.int(1, 10)] for _ in range(Q)]
    return {"nums": [rng.int(0, 1000) for _ in range(N)], "queries": queries}
