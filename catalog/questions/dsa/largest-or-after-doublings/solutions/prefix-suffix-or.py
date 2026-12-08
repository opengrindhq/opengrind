def maximum_or(nums: list[int], k: int) -> int:
    n = len(nums)
    # suffix[i] is the OR of nums[i:], so the OR of everything after index i is suffix[i + 1].
    suffix = [0] * (n + 1)
    for i in range(n - 1, -1, -1):
        suffix[i] = suffix[i + 1] | nums[i]
    best = 0
    prefix = 0
    for i in range(n):
        best = max(best, prefix | suffix[i + 1] | (nums[i] << k))
        prefix |= nums[i]
    return best
