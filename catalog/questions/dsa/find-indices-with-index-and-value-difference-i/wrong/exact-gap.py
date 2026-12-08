def find_indices(nums: list[int], index_difference: int, value_difference: int) -> list[int]:
    # Wrong on purpose: only compares positions exactly index_difference apart.
    for i in range(len(nums) - index_difference):
        j = i + index_difference
        if abs(nums[i] - nums[j]) >= value_difference:
            return [i, j]
    return [-1, -1]
