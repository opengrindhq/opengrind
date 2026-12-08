"""Generators for the large tests. Each takes the harness's seeded `rng` and returns the arguments by name.
Expected outputs are computed by the build, never written here."""


def random_lists(rng):
    # Both lists at the length limit, values drawn from the whole range.
    return {
        "nums1": [rng.int(1, 100) for _ in range(100)],
        "nums2": [rng.int(1, 100) for _ in range(100)],
    }


def full_pair(rng):
    # Every position in both lists holds the largest value.
    return {"nums1": [100] * 100, "nums2": [100] * 100}


def disjoint_halves(rng):
    # The low values and the high values never meet.
    return {
        "nums1": [rng.int(1, 50) for _ in range(100)],
        "nums2": [rng.int(51, 100) for _ in range(100)],
    }
