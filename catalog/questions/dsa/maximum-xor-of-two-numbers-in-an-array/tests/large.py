"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""

N = 200_000


def random_values(rng):
    return {"nums": [rng.int(0, 2_147_483_647) for _ in range(N)]}


def split_top_bit(rng):
    # Half the values are below 2^30 and half have bit 30 set, so the best pair must use that top bit.
    nums = [rng.int(0, 1_073_741_823) for _ in range(N // 2)] + [rng.int(1_073_741_824, 2_147_483_647) for _ in range(N // 2)]
    rng.shuffle(nums)
    return {"nums": nums}


def clustered_values(rng):
    # Every value sits within 100 of 10^9, so the high bits match and there are many duplicates.
    return {"nums": [rng.int(1_000_000_000, 1_000_000_100) for _ in range(N)]}
