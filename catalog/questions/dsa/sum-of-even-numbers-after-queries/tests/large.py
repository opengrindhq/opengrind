def large_evens(rng):
    n = 10_000
    nums = [rng.int(-5000, 5000) * 2 for _ in range(n)]
    queries = [[rng.int(-1000, 1000) * 2, rng.int(0, n - 1)] for _ in range(n)]
    return {"nums": nums, "queries": queries}


def large_random(rng):
    n = 10_000
    nums = [rng.int(-10_000, 10_000) for _ in range(n)]
    queries = [[rng.int(-10_000, 10_000), rng.int(0, n - 1)] for _ in range(n)]
    return {"nums": nums, "queries": queries}
