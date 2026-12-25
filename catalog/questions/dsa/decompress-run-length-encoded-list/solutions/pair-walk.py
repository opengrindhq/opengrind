def decompress_rle_list(nums: list[int]) -> list[int]:
    result = []
    for i in range(0, len(nums), 2):
        count, value = nums[i], nums[i + 1]
        result.extend([value] * count)
    return result
