# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.
# Expected outputs are computed by the build, never written here.

N = 100000


def random_perm(rng):
    nums = list(range(N))
    rng.shuffle(nums)
    return {"nums": nums}


def sorted_large(rng):
    return {"nums": list(range(N))}


def high_block(rng):
    # Values below 65536 stay in place, so every out-of-place value has bit 16 (the value 65536) set and the answer is large.
    tail = list(range(65536, N))
    rng.shuffle(tail)
    return {"nums": list(range(65536)) + tail}
