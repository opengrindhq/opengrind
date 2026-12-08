"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def _pair_count(n):
    return n * (n - 1) // 2


def random_pairs(rng):
    total = _pair_count(N)
    nums = [rng.int(1, 50_000) for _ in range(N)]
    queries = [0, total - 1] + [rng.int(0, total - 1) for _ in range(N - 2)]
    return {"nums": nums, "queries": queries}


def ones_pairs(rng):
    total = _pair_count(N)
    return {"nums": [1] * N, "queries": [rng.int(0, total - 1) for _ in range(N)]}


def spread_high(rng):
    total = _pair_count(N)
    nums = [50_000 - rng.int(0, 500) for _ in range(N)]
    queries = [0, total - 1] + [rng.int(0, total - 1) for _ in range(N - 2)]
    return {"nums": nums, "queries": queries}


def medium_pairs(rng):
    total = _pair_count(30)
    return {
        "nums": [rng.int(1, 200) for _ in range(30)],
        "queries": [rng.int(0, total - 1) for _ in range(12)],
    }
