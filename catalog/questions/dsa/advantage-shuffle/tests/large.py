"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000
MAX = 10**9


def random_arrays(rng):
    # Small values keep the stored answer short; the 10^9 limit is covered by a small test.
    nums1 = [rng.int(0, 100) for _ in range(N)]
    nums2 = [rng.int(0, 100) for _ in range(N)]
    return {"nums1": nums1, "nums2": nums2}


def rising_opponents(rng):
    # The opponents rise steadily, so every position needs a careful choice of which number to spend.
    nums1 = [rng.int(0, 100) for _ in range(N)]
    nums2 = sorted(rng.int(0, MAX) for _ in range(N))
    return {"nums1": nums1, "nums2": nums2}


def two_values(rng):
    # Only 0 and 10^9 appear, so most positions tie and the answer depends on counts.
    nums1 = [rng.int(0, 1) * MAX for _ in range(N)]
    nums2 = [rng.int(0, 1) * MAX for _ in range(N)]
    return {"nums1": nums1, "nums2": nums2}
