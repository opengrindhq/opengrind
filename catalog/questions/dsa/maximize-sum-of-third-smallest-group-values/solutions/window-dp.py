def max_third_sum(nums: list[int]) -> int:
    n = len(nums)
    dp = [-1] * (n + 1)  # -1 marks a prefix that can't be split
    dp[0] = 0
    for start in range(n):
        if dp[start] < 0:
            continue
        window = []
        for end in range(start + 1, n + 1):
            window.append(nums[end - 1])
            window.sort()
            del window[3:]
            if end - start >= 3:
                dp[end] = max(dp[end], dp[start] + window[2])
    return dp[n]
