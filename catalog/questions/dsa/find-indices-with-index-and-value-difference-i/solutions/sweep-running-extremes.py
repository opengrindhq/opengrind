def find_indices(nums: list[int], index_difference: int, value_difference: int) -> list[int]:
    low = high = -1  # positions of the smallest and the largest value seen so far
    for j in range(index_difference, len(nums)):
        i = j - index_difference
        if low == -1 or nums[i] < nums[low]:
            low = i
        if high == -1 or nums[i] > nums[high]:
            high = i
        if nums[j] - nums[low] >= value_difference:
            return [low, j]
        if nums[high] - nums[j] >= value_difference:
            return [high, j]
    return [-1, -1]
