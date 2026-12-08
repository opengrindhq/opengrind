def split_into_four_parts(nums: list[int]) -> list[list[int]]:
    size = len(nums) // 4
    return [nums[:size], nums[size:2 * size], nums[2 * size:3 * size], nums[3 * size:]]
