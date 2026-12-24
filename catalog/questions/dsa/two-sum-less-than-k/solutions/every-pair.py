def two_sum_less_than_k(nums: list[int], k: int) -> int:
    best = -1
    n = len(nums)
    for i in range(n - 1):
        for j in range(i + 1, n):
            total = nums[i] + nums[j]
            if total < k and total > best:
                best = total
    return best
