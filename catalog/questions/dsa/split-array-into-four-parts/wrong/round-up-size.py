def split_into_four_parts(nums: list[int]) -> list[list[int]]:
    # Wrong on purpose: the part size is rounded up instead of down.
    size = (len(nums) + 3) // 4
    return [nums[:size], nums[size:2 * size], nums[2 * size:3 * size], nums[3 * size:]]
