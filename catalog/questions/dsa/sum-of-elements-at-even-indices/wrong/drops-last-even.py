def sum_even_indices(nums: list[int]) -> int:
    # Wrong on purpose: the loop stops one short, so an even last index is skipped.
    total = 0
    for i in range(0, len(nums) - 1, 2):
        total += nums[i]
    return total
