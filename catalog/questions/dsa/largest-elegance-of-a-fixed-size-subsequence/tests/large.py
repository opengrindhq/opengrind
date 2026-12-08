"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 100_000


def medium_random(rng):
    items = [[rng.int(1, 100), rng.int(1, 12)] for _ in range(30)]
    return {"items": items, "k": 12}


def random_items(rng):
    items = [[rng.int(1, 10**9), rng.int(1, N)] for _ in range(N)]
    return {"items": items, "k": N // 2}


def limit_profits(rng):
    # Every profit at the limit, with categories spread out: the largest possible total, with many categories.
    items = [[10**9, rng.int(1, N)] for _ in range(N)]
    return {"items": items, "k": N}


def one_category(rng):
    # Every item in one category, so only the single best profit can count as a category.
    items = [[rng.int(1, 10**9), 1] for _ in range(N)]
    return {"items": items, "k": 1}
