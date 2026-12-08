# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
N = 100_000


def large_random(rng):
    intervals = []
    for _ in range(N):
        lo = rng.int(0, 10**9 - 1000)
        intervals.append([lo, lo + rng.int(0, 1000)])
    return {"intervals": intervals, "k": rng.int(0, 10**6)}


def large_disjoint(rng):
    # Groups start about 10,000 apart and never touch, so a large k bridges a long run.
    intervals = []
    for i in range(N):
        lo = i * 10_000 + rng.int(0, 5)
        intervals.append([lo, lo + rng.int(0, 3)])
    return {"intervals": intervals, "k": rng.int(0, 10**9)}


def large_chain(rng):
    # Every interval overlaps the next, so the whole list is one group, given in shuffled order.
    items = [[i * 10, i * 10 + 15] for i in range(N)]
    rng.shuffle(items)
    return {"intervals": items, "k": 0}
