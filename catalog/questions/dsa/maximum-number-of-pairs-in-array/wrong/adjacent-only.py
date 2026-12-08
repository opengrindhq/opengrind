def number_of_pairs(nums: list[int]) -> list[int]:
    # Wrong on purpose: pairs only neighbours that happen to be equal.
    pairs, leftover, i = 0, 0, 0
    while i < len(nums):
        if i + 1 < len(nums) and nums[i] == nums[i + 1]:
            pairs += 1
            i += 2
        else:
            leftover += 1
            i += 1
    return [pairs, leftover]
