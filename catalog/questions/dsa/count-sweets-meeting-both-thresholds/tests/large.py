# Generators for the large tests. Each takes the harness's seeded rng (catalog/schema/rng.py) and returns
# the arguments by name. Expected outputs are computed by the build, never written here.

N = 100_000
Q = 100_000


def small_random(rng):
    n = rng.int(4, 8)
    q = rng.int(3, 5)
    sweet = [rng.int(0, 10) for _ in range(n)]
    expiry = [rng.int(0, 10) for _ in range(n)]
    queries = [[rng.int(0, 10), rng.int(0, 10)] for _ in range(q)]
    return {'sweet': sweet, 'expiry': expiry, 'queries': queries}


def big_random(rng):
    sweet = [rng.int(0, 1_000_000_000) for _ in range(N)]
    expiry = [rng.int(0, 1_000_000_000) for _ in range(N)]
    queries = [[rng.int(0, 1_000_000_000), rng.int(0, 1_000_000_000)] for _ in range(Q)]
    return {'sweet': sweet, 'expiry': expiry, 'queries': queries}


def big_equal(rng):
    # Every sweet at the top of the range, so only the expiry decides; the queries sit at the top too.
    sweet = [1_000_000_000] * N
    expiry = [rng.int(999_999_997, 1_000_000_000) for _ in range(N)]
    queries = [[1_000_000_000, rng.int(999_999_997, 1_000_000_000)] for _ in range(Q)]
    return {'sweet': sweet, 'expiry': expiry, 'queries': queries}


def big_sorted(rng):
    # Sweetness rises while expiry falls along the row.
    sweet = [i * 10_000 + 1 for i in range(N)]
    expiry = [1_000_000_000 - i * 10_000 for i in range(N)]
    queries = [[rng.int(0, 1_000_000_000), rng.int(0, 1_000_000_000)] for _ in range(Q)]
    return {'sweet': sweet, 'expiry': expiry, 'queries': queries}
