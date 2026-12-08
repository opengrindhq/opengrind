"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_ranges(rng):
    nums = [rng.int(1, 100_000) for _ in range(N)]
    queries = []
    for _ in range(N):
        start = rng.int(0, N - 1)
        queries.append([start, min(N - 1, start + rng.int(0, 2_000))])
    return {"nums": nums, "queries": queries}


def mostly_alternating(rng):
    # Even and odd numbers take turns; the parity of nums[i] is i % 2.
    nums = [2 * rng.int(1, 49_999) + i % 2 for i in range(N)]
    # A few spots where a number repeats its neighbour, so the parity doesn't change there.
    for _ in range(300):
        j = rng.int(1, N - 1)
        nums[j] = nums[j - 1]
    queries = []
    for _ in range(N):
        start = rng.int(0, N - 1)
        queries.append([start, min(N - 1, start + rng.int(0, 2_000))])
    return {"nums": nums, "queries": queries}


def single_cells(rng):
    nums = [rng.int(1, 100_000) for _ in range(N)]
    queries = [[i, i] for i in range(N)]
    rng.shuffle(queries)
    return {"nums": nums, "queries": queries}
