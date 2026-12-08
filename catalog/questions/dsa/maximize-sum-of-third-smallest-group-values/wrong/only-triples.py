def max_third_sum(nums: list[int]) -> int:
    # Wrong on purpose: only groups of exactly three are allowed, cut in order.
    n = len(nums)
    if n % 3 != 0:
        return -1
    total = 0
    for start in range(0, n, 3):
        total += sorted(nums[start:start + 3])[2]
    return total
