"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100_000


def random_sets(rng):
    # Two random sets of values, each sorted. Shared values turn up about a thousand times.
    first = sorted(rng.sample(range(1, 10_000_001), N))
    second = sorted(rng.sample(range(1, 10_000_001), N))
    return {"nums1": first, "nums2": second}


def block_overlap(rng):
    # The second list starts halfway up the first, so its first half is shared.
    return {"nums1": list(range(1, N + 1)), "nums2": list(range(50_001, 50_001 + N))}


def odd_even(rng):
    # Odd values against even values: no value is shared, and the sum passes the modulus.
    return {"nums1": list(range(1, 2 * N, 2)), "nums2": list(range(2, 2 * N + 1, 2))}
