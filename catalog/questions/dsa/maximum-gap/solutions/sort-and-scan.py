def maximum_gap(nums):
    if len(nums) < 2:
        return 0
    s = sorted(nums)
    return max(b - a for a, b in zip(s, s[1:]))
