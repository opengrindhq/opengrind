"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_candies(rng):
    counts = [rng.int(1, 100_000) for _ in range(N)]
    queries = [[rng.int(0, N - 1), rng.int(0, 10**9), rng.int(1, 5_000)] for _ in range(N)]
    return {"candies_count": counts, "queries": queries}


def small_caps(rng):
    # Tiny types, so the favorite type is usually reached within a few days.
    counts = [rng.int(1, 3) for _ in range(N)]
    queries = [[rng.int(0, N - 1), rng.int(0, 200_000), rng.int(1, 3)] for _ in range(N)]
    return {"candies_count": counts, "queries": queries}


def limit_queries(rng):
    # Big types and days and caps close to 10^9, where the products are at their largest.
    counts = [rng.int(90_000, 100_000) for _ in range(N)]
    queries = [[rng.int(0, N - 1), rng.int(10**9 - 10**6, 10**9), rng.int(10**9 - 10**6, 10**9)] for _ in range(N)]
    return {"candies_count": counts, "queries": queries}
