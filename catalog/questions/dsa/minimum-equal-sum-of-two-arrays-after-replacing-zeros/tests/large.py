"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
LIMIT = 1_000_000


def random_lists(rng):
    def row():
        return [0 if rng.int(0, 3) == 0 else rng.int(1, LIMIT) for _ in range(N)]
    return {"nums1": row(), "nums2": row()}


def zeros_against_limit(rng):
    # One list is all blanks; the other holds the largest value in every slot and has no blanks.
    return {"nums1": [0] * N, "nums2": [LIMIT] * N}


def limit_against_zeros(rng):
    return {"nums1": [LIMIT] * N, "nums2": [0] * N}
