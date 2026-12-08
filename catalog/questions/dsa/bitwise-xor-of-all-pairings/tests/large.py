"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_big(rng):
    # Random values across the whole range, with the two lengths one apart.
    return {"nums1": [rng.int(0, 10**9) for _ in range(N)], "nums2": [rng.int(0, 10**9) for _ in range(N - 1)]}


def even_big(rng):
    # Both arrays at the length limit and both even: every value cancels out, so the answer is zero.
    a = [rng.int(0, 10**9) for _ in range(N)]
    b = [rng.int(0, 10**9) for _ in range(N)]
    a[0] = 10**9
    b[0] = 0
    return {"nums1": a, "nums2": b}


def lopsided(rng):
    # A single number against a full array: only the full array's XOR survives.
    return {"nums1": [rng.int(0, 10**9)], "nums2": [rng.int(0, 10**9) for _ in range(N)]}
