"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
The expected answers are computed by the build, never written here."""

N = 100_000


def random_scores(rng):
    # Random values at the limits in size, with k anywhere from 1 to n.
    return {
        "nums1": [rng.int(0, 100_000) for _ in range(N)],
        "nums2": [rng.int(0, 100_000) for _ in range(N)],
        "k": rng.int(1, N),
    }


def all_max(rng):
    # Every value at the top of its range, and k equal to n.
    return {"nums1": [100_000] * N, "nums2": [100_000] * N, "k": N}


def falling_weights(rng):
    # nums1 rises while nums2 falls, so the best positions are not the ones a greedy pass favours first.
    return {"nums1": list(range(N)), "nums2": [100_000 - i for i in range(N)], "k": 50_000}
