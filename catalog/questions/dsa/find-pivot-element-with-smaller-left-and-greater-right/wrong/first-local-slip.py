def find_pivot(nums: list[int]) -> int:
    # Wrong on purpose: only the two neighbours are compared, and a missing neighbour counts as passing.
    n = len(nums)
    for i in range(n):
        left_ok = i == 0 or nums[i - 1] < nums[i]
        right_ok = i == n - 1 or nums[i + 1] > nums[i]
        if left_ok and right_ok:
            return nums[i]
    return -1
