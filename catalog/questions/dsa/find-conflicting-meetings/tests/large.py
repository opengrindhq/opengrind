"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def random_row(rng):
    meetings = []
    for _ in range(N):
        s = rng.int(0, 10**9 - 1)
        e = min(10**9, s + rng.int(1, 1000))
        meetings.append([s, e])
    return {"meetings": meetings}


def disjoint_row(rng):
    # Meeting i covers [10000 i, 10000 i + 9999], so no two ever overlap. Shuffled so order is hidden.
    meetings = [[i * 10000, i * 10000 + 9999] for i in range(N)]
    rng.shuffle(meetings)
    return {"meetings": meetings}


def long_overlap(rng):
    # Every meeting ends at the limit, so every pair overlaps.
    return {"meetings": [[rng.int(0, 10**9 - 1), 10**9] for _ in range(N)]}
