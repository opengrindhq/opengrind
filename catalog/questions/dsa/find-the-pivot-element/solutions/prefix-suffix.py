def find_pivot_element(nums: list[int]) -> int:
    n = len(nums)
    suffix_min = [float('inf')] * (n + 1)
    for i in range(n - 1, -1, -1):
        suffix_min[i] = min(nums[i], suffix_min[i + 1])
    left_max = float('-inf')
    for i, x in enumerate(nums):
        if left_max < x < suffix_min[i + 1]:
            return i
        left_max = max(left_max, x)
    return -1
