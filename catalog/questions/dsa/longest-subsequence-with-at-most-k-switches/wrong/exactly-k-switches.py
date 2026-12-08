def longest_subsequence(nums: list[int], k: int) -> int:
    # Wrong on purpose: only counts subsequences whose switch count is exactly k.
    n = len(nums)
    missing = -1
    dp = [[missing] * (k + 1) for _ in range(n)]
    for i in range(n):
        dp[i][0] = 1
        for p in range(i):
            for j in range(k + 1):
                if dp[p][j] < 0:
                    continue
                if nums[p] == nums[i]:
                    dp[i][j] = max(dp[i][j], dp[p][j] + 1)
                elif j + 1 <= k:
                    dp[i][j + 1] = max(dp[i][j + 1], dp[p][j] + 1)
    return max(0, max(dp[i][k] for i in range(n)))
