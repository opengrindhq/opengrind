N = 100_000
Q = 100_000


def random_case(rng):
    nums = [rng.int(0, 1) for _ in range(N)]
    queries = []
    for _ in range(Q):
        a = rng.int(0, N - 1)
        b = rng.int(0, N - 1)
        queries.append([min(a, b), max(a, b)])
    return {"nums": nums, "queries": queries}


def sparse_case(rng):
    nums = [1 if rng.int(0, 999) == 0 else 0 for _ in range(N)]
    queries = []
    for _ in range(Q):
        queries.append([rng.int(0, N // 2 - 1), rng.int(N // 2, N - 1)])
    return {"nums": nums, "queries": queries}


def mostly_ones_case(rng):
    nums = [1] * N
    nums[N // 2] = 0
    queries = [[0, N - 1]]
    for _ in range(Q - 1):
        a = rng.int(0, N - 1)
        b = rng.int(0, N - 1)
        queries.append([min(a, b), max(a, b)])
    return {"nums": nums, "queries": queries}
