def count_k_difference(nums: list[int], k: int) -> int:
    n = len(nums)
    pairs = 0
    for i in range(n):
        for j in range(i + 1, n):
            gap = abs(nums[i] - nums[j])
            if gap == k:
                pairs += 1
    return pairs
