def sort_adjacent_pairs(nums: list[int]) -> list[int]:
    # Wrong on purpose: every pair is swapped, even when it is already in order.
    result = list(nums)
    for i in range(0, len(result) - 1, 2):
        result[i], result[i + 1] = result[i + 1], result[i]
    return result
