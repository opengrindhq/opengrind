"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_heights(rng):
    return {"heights": [rng.int(1, 10**9) for _ in range(N)]}


def all_max(rng):
    # Every tower at the limit: the largest possible total, 1000 times 10^9.
    return {"heights": [10**9] * N}


def mountain(rng):
    # Rising to the middle, then falling, with noise on every tower.
    left = [1 + i * 10**6 + rng.int(0, 999) for i in range(N // 2)]
    right = [1 + (N - 1 - i) * 10**6 + rng.int(0, 999) for i in range(N // 2, N)]
    return {"heights": left + right}
