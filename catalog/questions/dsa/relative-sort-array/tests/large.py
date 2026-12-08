"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000
MAX_VALUE = 1000


def random_pair(rng):
    # Random values across the whole range; arr2 takes a shuffled sample of the distinct values in arr1.
    arr1 = [rng.int(0, MAX_VALUE) for _ in range(N)]
    seen = [False] * (MAX_VALUE + 1)
    distinct = []
    for v in arr1:
        if not seen[v]:
            seen[v] = True
            distinct.append(v)
    rng.shuffle(distinct)
    k = min(rng.int(1, 300), len(distinct))
    return {"arr1": arr1, "arr2": distinct[:k]}


def sparse_pair(rng):
    # Only five distinct values, each with about two hundred copies, and arr2 lists all five shuffled.
    pool = []
    while len(pool) < 5:
        v = rng.int(0, MAX_VALUE)
        if v not in pool:
            pool.append(v)
    arr1 = [pool[i % 5] for i in range(N)]
    rng.shuffle(arr1)
    rng.shuffle(pool)
    return {"arr1": arr1, "arr2": pool}


def same_value(rng):
    # Every element is the largest value, so the answer is the input again.
    return {"arr1": [MAX_VALUE] * N, "arr2": [MAX_VALUE]}
