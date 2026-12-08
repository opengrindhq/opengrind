# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 100_000


def random_values(rng):
    # Values spread over the full range, with random query ranges of any length.
    nums = [rng.int(0, 1_000_000_000) for _ in range(N)]
    queries = []
    for _ in range(N):
        l = rng.int(0, N - 1)
        r = rng.int(l, N - 1)
        queries.append([l, r])
    return {"nums": nums, "queries": queries}


def small_range(rng):
    # Only 61 distinct values, so most ranges longer than a few positions contain a repeat.
    nums = [rng.int(0, 60) for _ in range(N)]
    queries = []
    for _ in range(N):
        l = rng.int(0, N - 1)
        r = min(N - 1, l + rng.int(0, 40))
        queries.append([l, r])
    return {"nums": nums, "queries": queries}


def distinct_permutation(rng):
    # Every value is different, so every query is unique; the answers are all true.
    nums = list(range(N))
    rng.shuffle(nums)
    queries = []
    for _ in range(N):
        l = rng.int(0, N - 1)
        r = rng.int(l, N - 1)
        queries.append([l, r])
    return {"nums": nums, "queries": queries}
