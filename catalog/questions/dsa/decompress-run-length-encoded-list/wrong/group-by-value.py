def decompress_rle_list(nums: list[int]) -> list[int]:
    # Wrong on purpose: copies of one value are merged into a single block at its first appearance.
    totals = {}
    for i in range(0, len(nums), 2):
        totals[nums[i + 1]] = totals.get(nums[i + 1], 0) + nums[i]
    result = []
    for value, total in totals.items():
        result.extend([value] * total)
    return result
