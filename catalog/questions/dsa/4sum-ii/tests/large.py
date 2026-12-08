"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200
LIMIT = 2 ** 28


def random_wide(rng):
    return {
        "nums1": [rng.int(-LIMIT, LIMIT) for _ in range(N)],
        "nums2": [rng.int(-LIMIT, LIMIT) for _ in range(N)],
        "nums3": [rng.int(-LIMIT, LIMIT) for _ in range(N)],
        "nums4": [rng.int(-LIMIT, LIMIT) for _ in range(N)],
    }


def random_narrow(rng):
    # Small values make many sums repeat, so the answer is large.
    return {
        "nums1": [rng.int(-50, 50) for _ in range(N)],
        "nums2": [rng.int(-50, 50) for _ in range(N)],
        "nums3": [rng.int(-50, 50) for _ in range(N)],
        "nums4": [rng.int(-50, 50) for _ in range(N)],
    }


def extreme_lists(rng):
    # Every value is at one of the two limits.
    def pick():
        return [LIMIT if rng.int(0, 1) == 0 else -LIMIT for _ in range(N)]
    return {"nums1": pick(), "nums2": pick(), "nums3": pick(), "nums4": pick()}
