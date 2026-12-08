"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""

N = 200


def random_merge(rng):
    ids1 = sorted(rng.sample(range(1, 1001), N))
    ids2 = sorted(rng.sample(range(1, 1001), N))
    return {
        "nums1": [[i, rng.int(1, 1000)] for i in ids1],
        "nums2": [[i, rng.int(1, 1000)] for i in ids2],
    }


def same_ids(rng):
    ids = sorted(rng.sample(range(1, 1001), N))
    return {
        "nums1": [[i, rng.int(1, 1000)] for i in ids],
        "nums2": [[i, rng.int(1, 1000)] for i in ids],
    }


def odd_and_even(rng):
    # The two lists never share an id, and their ids alternate across the whole range.
    return {
        "nums1": [[2 * i + 1, rng.int(1, 1000)] for i in range(N)],
        "nums2": [[2 * i + 2, rng.int(1, 1000)] for i in range(N)],
    }
