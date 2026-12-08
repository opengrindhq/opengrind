# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000
Q = 100_000


def _queries(rng, n, q):
    starts = []
    ends = []
    for _ in range(q):
        left = rng.int(1, n)
        right = rng.int(left, n)
        starts.append(left)
        ends.append(right)
    return starts, ends


def big_random(rng):
    arr = [rng.int(-1_000_000_000, 1_000_000_000) for _ in range(N)]
    starts, ends = _queries(rng, N, Q)
    return {'arr': arr, 'starts': starts, 'ends': ends}


def big_extremes(rng):
    # Only the two limit values, so many parts have equal values around the middle.
    arr = [1_000_000_000 if rng.int(0, 1) else -1_000_000_000 for _ in range(N)]
    starts, ends = _queries(rng, N, Q)
    return {'arr': arr, 'starts': starts, 'ends': ends}


def big_rising(rng):
    # Strictly rising, from near the lowest allowed value to near the highest.
    arr = [i * 20_000 - 1_000_000_000 for i in range(N)]
    starts, ends = _queries(rng, N, Q)
    return {'arr': arr, 'starts': starts, 'ends': ends}
