"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_max(rng):
    items = [[rng.int(1, 10**9), rng.int(1, 10**9)] for _ in range(N)]
    queries = [rng.int(1, 10**9) for _ in range(N)]
    return {"items": items, "queries": queries}


def rising_max(rng):
    # Prices climb in steps of 10,000, so every budget sees a long run of items and beauty is random.
    items = [[i * 10_000 + 1, rng.int(1, 10**9)] for i in range(N)]
    queries = [rng.int(1, 10**9) for _ in range(N)]
    return {"items": items, "queries": queries}


def full_max(rng):
    # Every price, beauty and budget at the limit: every answer is 10^9.
    items = [[10**9, 10**9] for _ in range(N)]
    queries = [10**9] * N
    return {"items": items, "queries": queries}
