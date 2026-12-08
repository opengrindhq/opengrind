"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
Q = 100_000
LIMIT = 1_000_000_000


def random_pairs(rng):
    nums1 = [rng.int(1, LIMIT) for _ in range(N)]
    nums2 = [rng.int(1, LIMIT) for _ in range(N)]
    queries = [[rng.int(1, LIMIT), rng.int(1, LIMIT)] for _ in range(Q)]
    return {"nums1": nums1, "nums2": nums2, "queries": queries}


def tied_values(rng):
    nums1 = [rng.int(1, 5) for _ in range(N)]
    nums2 = [rng.int(1, 5) for _ in range(N)]
    queries = [[rng.int(1, 5), rng.int(1, 5)] for _ in range(Q)]
    return {"nums1": nums1, "nums2": nums2, "queries": queries}


def limit_values(rng):
    nums1 = [LIMIT if rng.int(0, 1) else 1 for _ in range(N)]
    nums2 = [LIMIT if rng.int(0, 1) else 1 for _ in range(N)]
    queries = [[LIMIT, LIMIT] if rng.int(0, 1) else [1, LIMIT] for _ in range(Q)]
    return {"nums1": nums1, "nums2": nums2, "queries": queries}
