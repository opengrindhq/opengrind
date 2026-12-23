def pivot_index(nums: list[int]) -> int:
    n = len(nums)
    for i in range(n):
        left = 0
        for j in range(i):
            left += nums[j]
        right = 0
        for j in range(i + 1, n):
            right += nums[j]
        # nums[i] itself is in neither total.
        if left == right:
            return i
    return -1
