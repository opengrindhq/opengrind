def sort_adjacent_pairs(nums: list[int]) -> list[int]:
    result = list(nums)
    for i in range(0, len(result) - 1, 2):
        if result[i] > result[i + 1]:
            result[i], result[i + 1] = result[i + 1], result[i]
    return result
