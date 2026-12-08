"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 300
TOP = 4_000_000


def is_prime(n):
    if n < 2:
        return False
    d = 2
    while d * d <= n:
        if n % d == 0:
            return False
        d += 1
    return True


def big_random(rng):
    return {"nums": [[rng.int(1, TOP) for _ in range(N)] for _ in range(N)]}


def big_all_max(rng):
    # Every cell at the limit, and 4,000,000 is not prime: the answer is 0.
    return {"nums": [[TOP] * N for _ in range(N)]}


def big_primes(rng):
    # Random cells, but every main-diagonal cell holds a prime near the top of the range.
    grid = [[rng.int(1, TOP) for _ in range(N)] for _ in range(N)]
    for i in range(N):
        v = rng.int(3_000_000, TOP)
        while not is_prime(v):
            v = rng.int(3_000_000, TOP)
        grid[i][i] = v
    return {"nums": grid}
