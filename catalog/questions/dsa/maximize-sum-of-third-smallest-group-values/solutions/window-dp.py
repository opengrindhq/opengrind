def max_third_sum(nums: list[int]) -> int:
    n = len(nums)
    # dp[i] is the highest total for the first i values; -1 means no split yet
    dp = [0] + [-1] * n
    for start in range(n):
        if dp[start] < 0:
            continue
        first = second = third = float("inf")  # three smallest in the piece
        for end in range(start + 1, n + 1):
            value = nums[end - 1]
            if value < first:
                first, second, third = value, first, second
            elif value < second:
                second, third = value, second
            elif value < third:
                third = value
            if end - start >= 3:
                offer = dp[start] + third
                dp[end] = max(dp[end], offer)
    return dp[n]
