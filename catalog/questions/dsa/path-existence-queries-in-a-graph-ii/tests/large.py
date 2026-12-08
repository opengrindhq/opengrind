# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100000


def random_walk(rng):
    # Steps of 0 to 5000 between neighbours, so some links break and the nodes split into groups.
    nums = []
    value = 0
    for _ in range(N):
        nums.append(value)
        value += rng.int(0, 5000)
    queries = [[rng.int(0, N - 1), rng.int(0, N - 1)] for _ in range(N)]
    return {'nums': nums, 'max_diff': 4000, 'queries': queries}


def long_chain(rng):
    # Neighbours are exactly 10,000 apart, so every node links to the next: one unbroken chain.
    nums = [i * 10000 for i in range(N)]
    queries = [[rng.int(0, N - 1), rng.int(0, N - 1)] for _ in range(N)]
    return {'nums': nums, 'max_diff': 10000, 'queries': queries}


def two_blocks(rng):
    # Two runs of values far apart, so queries that cross the gap have no path.
    nums = [i * 10 + (i // 50000) * 100000000 for i in range(N)]
    queries = [[rng.int(0, N - 1), rng.int(0, N - 1)] for _ in range(N)]
    return {'nums': nums, 'max_diff': 10, 'queries': queries}
