def decompress_rle_list(nums: list[int]) -> list[int]:
    # Wrong on purpose: the answer is sorted before it is returned.
    result = []
    for i in range(0, len(nums), 2):
        result.extend([nums[i + 1]] * nums[i])
    return sorted(result)
