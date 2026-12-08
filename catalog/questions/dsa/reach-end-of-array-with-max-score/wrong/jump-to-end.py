def find_maximum_score(nums: list[int]) -> int:
    # Wrong on purpose: one jump from the first index straight to the last index.
    return (len(nums) - 1) * nums[0]
