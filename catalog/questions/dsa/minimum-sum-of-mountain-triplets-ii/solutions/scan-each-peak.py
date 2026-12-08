def minimum_sum(nums: list[int]) -> int:
    n = len(nums)
    best = -1
    for j in range(1, n - 1):
        left = [nums[i] for i in range(j) if nums[i] < nums[j]]
        right = [nums[k] for k in range(j + 1, n) if nums[k] < nums[j]]
        if left and right:
            total = min(left) + nums[j] + min(right)
            if best == -1 or total < best:
                best = total
    return best
