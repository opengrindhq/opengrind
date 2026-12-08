def zero_filled_subarray(nums: list[int]) -> int:
    ans = 0
    streak = 0
    for x in nums:
        if x == 0:
            streak += 1
            ans += streak
        else:
            streak = 0
    return ans
