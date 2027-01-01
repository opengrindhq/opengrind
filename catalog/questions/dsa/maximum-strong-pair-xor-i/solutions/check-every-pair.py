def maximum_strong_pair_xor(nums: list[int]) -> int:
    best = 0
    for i in range(len(nums)):
        for j in range(len(nums)):
            x, y = nums[i], nums[j]
            gap = abs(x - y)
            smaller = min(x, y)
            value = x ^ y
            if gap <= smaller:
                best = max(best, value)
    return best
