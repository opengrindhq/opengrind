# Generators for the large tests. Each takes the harness's seeded rng and returns the arguments by name.

N = 100_000


def random_row(rng):
    nums = []
    for _ in range(N):
        nums.append(rng.int(-1_000_000_000, 1_000_000_000))
    # Fix the first three so a valid triple always exists.
    nums[0] = -1_000_000_000
    nums[1] = 0
    nums[2] = 1_000_000_000
    return {"nums": nums}


def wide_row(rng):
    # Distinct values spread across the whole range, then shuffled.
    nums = [i * 20_000 - 1_000_000_000 for i in range(N)]
    rng.shuffle(nums)
    return {"nums": nums}


def increasing_row(rng):
    return {"nums": [i - 50_000 for i in range(N)]}
