def find_pairs(nums: list[int], k: int) -> int:
    # Wrong on purpose: counts pairs of positions, so a repeated value makes the same pair again.
    n = len(nums)
    return sum(1 for i in range(n) for j in range(i + 1, n) if abs(nums[i] - nums[j]) == k)
