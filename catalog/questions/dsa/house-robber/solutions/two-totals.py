def rob(nums: list[int]) -> int:
    # taken: the best total when the latest shop is robbed; skipped: when it is not.
    taken, skipped = 0, 0
    for money in nums:
        taken, skipped = skipped + money, max(taken, skipped)
    return max(taken, skipped)
