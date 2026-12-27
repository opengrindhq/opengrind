def find_pivot_element(nums: list[int]) -> int:
    n = len(nums)
    # suffix_min[j] is the smallest value from index j to the end. The extra slot stands for "nothing after".
    suffix_min = [float('inf')] * (n + 1)
    for j in range(n - 1, -1, -1):
        next_min = suffix_min[j + 1]  # smallest value after index j
        suffix_min[j] = min(nums[j], next_min)
    left_max = float('-inf')  # biggest value before index i
    for i, x in enumerate(nums):
        right_min = suffix_min[i + 1]  # smallest value after index i
        if left_max < x < right_min:
            return i
        left_max = max(left_max, x)
    return -1
