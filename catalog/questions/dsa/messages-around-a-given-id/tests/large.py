N = 100_000


def random_window(rng):
    seen = set()
    while len(seen) < N:
        seen.add(rng.int(0, 1_000_000_000))
    ids = sorted(seen)
    return {'ids': ids, 'target': ids[rng.int(0, N - 1)]}


def sparse_gap(rng):
    # Multiples of 10,000 only, so a target ending in 007 is never in the list.
    ids = [i * 10_000 for i in range(N)]
    return {'ids': ids, 'target': rng.int(0, 999_999) * 1000 + 7}


def first_is_target(rng):
    start = rng.int(0, 1000)
    ids = [start + 2 * i for i in range(N)]
    return {'ids': ids, 'target': ids[0]}
