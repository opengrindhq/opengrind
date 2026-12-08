# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100_000
M = 50_000


def no_sales(rng):
    counts = [rng.int(1, 100) for _ in range(N)]
    return {"counts": counts, "offer_days": [], "offer_types": []}


def random_sales(rng):
    # Random kinds on random days, so the answer sits well inside the range and a day-by-day scan is slow.
    counts = [rng.int(1, 100) for _ in range(N)]
    days = [rng.int(1, 20_000_000) for _ in range(M)]
    types = [rng.int(0, N - 1) for _ in range(M)]
    return {"counts": counts, "offer_days": days, "offer_types": types}


def all_cheap(rng):
    # Every kind needs 100 candies and has exactly one sale day, so the sales matter a lot.
    types = list(range(N))
    rng.shuffle(types)
    days = [rng.int(1, 5_000_000) for _ in range(N)]
    return {"counts": [100] * N, "offer_days": days, "offer_types": types}
