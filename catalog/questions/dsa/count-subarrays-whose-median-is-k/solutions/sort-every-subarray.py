def count_subarrays(nums: list[int], k: int) -> int:
    n = len(nums)
    total = 0
    for left in range(n):
        for right in range(left, n):
            window = sorted(nums[left:right + 1])
            if window[(len(window) - 1) // 2] == k:
                total += 1
    return total
