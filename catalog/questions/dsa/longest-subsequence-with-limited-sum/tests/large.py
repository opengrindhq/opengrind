N = 1000
M = 1000


def large_random(rng):
    nums = [rng.int(1, 1000000) for _ in range(N)]
    queries = [rng.int(1, 1000000) for _ in range(M)]
    return {"nums": nums, "queries": queries}


def large_increasing(rng):
    nums = [i + 1 for i in range(N)]
    queries = [rng.int(1, N * (N + 1) // 2) for _ in range(M)]
    return {"nums": nums, "queries": queries}


def large_all_equal(rng):
    nums = [1000] * N
    queries = [1000000] + [rng.int(1, 1000000) for _ in range(M - 1)]
    return {"nums": nums, "queries": queries}
