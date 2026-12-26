def number_of_pairs(nums: list[int]) -> list[int]:
    # Wrong on purpose: pairs a value only with the one right after it.
    pairs, leftover, i = 0, 0, 0
    while i < len(nums):
        value = nums[i]
        if i + 1 < len(nums) and nums[i + 1] == value:
            pairs += 1
            i += 2
        else:
            leftover += 1
            i += 1
    return [pairs, leftover]
