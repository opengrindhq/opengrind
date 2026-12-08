N = 100_000


def random_sizes(rng):
    return {'sizes': [[rng.int(1, 1000000000), rng.int(1, 1000000000)] for _ in range(N)]}


def max_batch(rng):
    # Both sides near the limit, so the products overflow fixed-width integers.
    return {'sizes': [[1000000000, rng.int(999999000, 1000000000)] for _ in range(N)]}


def ladder_batch(rng):
    # Two sides a few cells apart with a large smaller side, so a loop over the smaller side is far too slow.
    out = []
    for _ in range(N):
        n = rng.int(1, 999999000)
        out.append([n, n + rng.int(2, 1000)])
    return {'sizes': out}
