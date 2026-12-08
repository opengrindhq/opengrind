def smallest_unreachable_or(nums):
    present = set(nums)
    power = 1
    while power in present:
        power *= 2
    return power
