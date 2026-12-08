# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000
Q = 20_000
TOP = 1_000_000_000


def random_bulk(rng):
    # Random values and random ranges reaching the largest positions.
    nums = [rng.int(0, TOP) for _ in range(N)]
    queries = []
    for _ in range(Q):
        l = rng.int(1, TOP)
        r = rng.int(l, TOP)
        queries.append([l, r])
    return {"nums": nums, "queries": queries}


def uniform_bulk(rng):
    # Every value at the limit, so each copy sums far past the modulus.
    nums = [TOP] * N
    queries = [[1, TOP]]
    for _ in range(Q - 1):
        l = rng.int(1, TOP)
        r = rng.int(l, TOP)
        queries.append([l, r])
    return {"nums": nums, "queries": queries}
