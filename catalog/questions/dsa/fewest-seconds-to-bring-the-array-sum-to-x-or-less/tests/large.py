"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 1_000


def random_steps(rng):
    # Values start anywhere up to 1,000 and grow slowly, with the limit set near the range where the
    # answer is neither trivial nor impossible.
    return {
        "nums1": [rng.int(1, 1_000) for _ in range(N)],
        "nums2": [rng.int(0, 3) for _ in range(N)],
        "x": rng.int(440_000, 480_000),
    }


def max_steps(rng):
    # Every value at the limit and every step at the limit: no reset can keep up with the growth.
    return {"nums1": [1_000] * N, "nums2": [1_000] * N, "x": 0}


def zero_steps(rng):
    # Nothing grows, so the answer is how many of the largest values must be reset.
    return {
        "nums1": [rng.int(1, 1_000) for _ in range(N)],
        "nums2": [0] * N,
        "x": rng.int(0, 300_000),
    }
