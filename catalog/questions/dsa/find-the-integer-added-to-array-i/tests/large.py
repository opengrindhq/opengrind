"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 100


def random_block(rng):
    # A random block of values, then the same values shifted up by a random amount and shuffled.
    base = [rng.int(0, 900) for _ in range(N)]
    shift = rng.int(0, 100)
    nums2 = [v + shift for v in base]
    rng.shuffle(nums2)
    return {"nums1": base, "nums2": nums2}


def shifted_block(rng):
    # Values from 800 to 1000, with one at the top limit, shifted down by a random amount.
    base = [rng.int(800, 1000) for _ in range(N)]
    base[0] = 1000
    down = rng.int(0, min(base))
    return {"nums1": base, "nums2": [v - down for v in base]}


def full_block(rng):
    # Every value is 0 and becomes 1000: the largest possible shift.
    return {"nums1": [0] * N, "nums2": [1000] * N}
