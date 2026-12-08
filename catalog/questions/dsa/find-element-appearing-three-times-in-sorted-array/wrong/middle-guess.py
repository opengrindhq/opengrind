def find_triple(nums: list[int]) -> int:
    # Wrong on purpose: assume the triple always sits at the middle index.
    return nums[len(nums) // 2]
