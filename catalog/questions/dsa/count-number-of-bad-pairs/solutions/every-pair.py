def count_bad_pairs(nums: list[int]) -> int:
    bad = 0
    n = len(nums)
    for i in range(n - 1):
        for j in range(i + 1, n):
            position_gap = j - i
            value_gap = nums[j] - nums[i]
            if position_gap != value_gap:
                bad += 1
    return bad
