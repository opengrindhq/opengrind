"""Generators for the large tests. Each takes the harness's seeded `rng` (catalog/schema/rng.py) and returns
the arguments by name. Expected outputs are computed by the build, never written here."""


def random_balanced(rng):
    # Draw one group of 100 numbers, then fill the other group until it has the same total.
    while True:
        a = [rng.int(1, 100) for _ in range(100)]
        b = [rng.int(1, 100) for _ in range(99)]
        last = sum(a) - sum(b)
        if 1 <= last <= 100:
            b.append(last)
            break
    nums = a + b
    rng.shuffle(nums)
    return {"nums": nums}


def random_odd(rng):
    # Random numbers with an odd total: one change of one number by one flips the parity.
    nums = [rng.int(1, 100) for _ in range(200)]
    if sum(nums) % 2 == 0:
        nums[0] = nums[0] + 1 if nums[0] < 100 else nums[0] - 1
    return {"nums": nums}


def random_free(rng):
    return {"nums": [rng.int(1, 100) for _ in range(200)]}


def random_even_gap(rng):
    # Every number is even, so every group total is even; half the total is odd, so no split exists.
    nums = [2 * rng.int(1, 50) for _ in range(200)]
    total = sum(nums)
    if total % 4 == 0:
        nums[0] = nums[0] + 2 if nums[0] < 100 else nums[0] - 2
    return {"nums": nums}
