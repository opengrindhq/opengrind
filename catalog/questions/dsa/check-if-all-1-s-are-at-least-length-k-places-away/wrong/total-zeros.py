def k_length_apart(nums: list[int], k: int) -> bool:
    # Wrong on purpose: checks the total, so a wide gap can hide a short one.
    ones = 0
    zeros = 0
    for i, v in enumerate(nums):
        if v == 1:
            ones += 1
        else:
            zeros += 1
    needed = k * (ones - 1)
    return ones < 2 or zeros >= needed
