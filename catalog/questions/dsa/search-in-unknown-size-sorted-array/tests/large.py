"""Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name."""

N = 100_000


def hit_random(rng):
    # Sorted values with gaps of at least 2, starting near the middle of the range.
    vals = []
    v = -500_000_000
    for _ in range(N):
        v += rng.int(2, 10_000)
        vals.append(v)
    return {"values": vals, "k": vals[rng.int(0, N - 1)]}


def miss_random(rng):
    # Gaps are at least 2, so one more than any value is never in the list.
    vals = []
    v = -500_000_000
    for _ in range(N):
        v += rng.int(2, 10_000)
        vals.append(v)
    return {"values": vals, "k": vals[rng.int(0, N - 2)] + 1}


def last_element(rng):
    # The target is the largest value, so the search has to reach the far end of the list.
    vals = []
    v = -500_000_000
    for _ in range(N):
        v += rng.int(2, 10_000)
        vals.append(v)
    return {"values": vals, "k": vals[-1]}
