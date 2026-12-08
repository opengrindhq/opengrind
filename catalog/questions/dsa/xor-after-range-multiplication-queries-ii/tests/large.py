# Generators for the large tests. Each takes the seeded rng and returns the arguments by name.

N = 10000


def random_case(rng):
    nums = [rng.int(0, 10 ** 9) for _ in range(N)]
    queries = []
    for _ in range(N):
        l = rng.int(0, N - 1)
        r = rng.int(l, N - 1)
        queries.append([l, r, rng.int(1, N), rng.int(1, 100000)])
    return {"nums": nums, "queries": queries}


def small_strides(rng):
    # Steps of 1 to 50 only, so the grouped pass does most of the work.
    nums = [rng.int(0, 10 ** 9) for _ in range(N)]
    queries = []
    for _ in range(N):
        l = rng.int(0, 99)
        r = rng.int(N - 100, N - 1)
        queries.append([l, r, rng.int(1, 50), rng.int(1, 100000)])
    return {"nums": nums, "queries": queries}


def large_strides(rng):
    # Steps of 60 or more, so each query is simulated directly with few steps.
    nums = [rng.int(0, 10 ** 9) for _ in range(N)]
    queries = []
    for _ in range(N):
        l = rng.int(0, N - 1)
        r = rng.int(l, N - 1)
        queries.append([l, r, rng.int(60, N), rng.int(1, 100000)])
    return {"nums": nums, "queries": queries}


def medium_random(rng):
    nums = [rng.int(0, 10 ** 9) for _ in range(500)]
    queries = []
    for _ in range(500):
        l = rng.int(0, 499)
        r = rng.int(l, 499)
        queries.append([l, r, rng.int(1, 500), rng.int(1, 100000)])
    return {"nums": nums, "queries": queries}


def medium_strides(rng):
    nums = [rng.int(0, 1000) for _ in range(400)]
    queries = []
    for _ in range(300):
        l = rng.int(0, 399)
        r = rng.int(l, 399)
        queries.append([l, r, rng.int(1, 20), rng.int(1, 100000)])
    return {"nums": nums, "queries": queries}
