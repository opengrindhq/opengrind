"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1000


def random_long(rng):
    return {
        "nums1": [rng.int(1, 1_000_000_000) for _ in range(N)],
        "nums2": [rng.int(1, 1_000_000_000) for _ in range(N)],
    }


def ramp_long(rng):
    # Both arrays rise steadily from the top of the range, so the last values are already the largest and no swap is needed.
    return {
        "nums1": [1_000_000_000 - (N - i) * 1000 for i in range(N)],
        "nums2": [1_000_000_000 - (N - i) * 1000 + 500 for i in range(N)],
    }
