"""Generators for the large and medium tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and
returns the arguments by name. Expected outputs are computed by the build, never written here."""


def medium_small_values(rng):
    # Short rows with values 1 to 3: enough for the exponential search to be too slow.
    a = [rng.int(1, 3) for _ in range(rng.int(18, 20))]
    b = [rng.int(1, 3) for _ in range(rng.int(18, 20))]
    return {"nums1": a, "nums2": b}


def medium_wider_values(rng):
    a = [rng.int(1, 5) for _ in range(rng.int(18, 20))]
    b = [rng.int(1, 5) for _ in range(rng.int(18, 20))]
    return {"nums1": a, "nums2": b}


def large_random_values(rng):
    # Both rows at the length limit, values spread over the whole range.
    return {"nums1": [rng.int(1, 2000) for _ in range(500)], "nums2": [rng.int(1, 2000) for _ in range(500)]}


def large_three_values(rng):
    # Both rows at the length limit with only three values, so many lines can be drawn.
    return {"nums1": [rng.int(1, 3) for _ in range(500)], "nums2": [rng.int(1, 3) for _ in range(500)]}


def large_all_equal(rng):
    return {"nums1": [2000] * 500, "nums2": [2000] * 500}


def large_reversed(rng):
    # The top row falls while the bottom row rises over the same values, so only one line fits.
    return {"nums1": list(range(2000, 1500, -1)), "nums2": list(range(1501, 2001))}
