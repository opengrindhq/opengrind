def decompress_rle_list(nums: list[int]) -> list[int]:
    # Wrong on purpose: all copies of one value are written together, at the place of its first pair.
    totals = {}
    for i in range(0, len(nums), 2):
        count, value = nums[i], nums[i + 1]
        totals[value] = totals.get(value, 0) + count
    result = []
    for value, total in totals.items():
        result.extend([value] * total)
    return result
