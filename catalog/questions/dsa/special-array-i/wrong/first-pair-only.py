def is_array_special(nums: list[int]) -> bool:
    # Wrong on purpose: only the first pair is checked.
    if len(nums) < 2:
        return True
    return (nums[0] + nums[1]) % 2 == 1
