def longest_subsequence(nums: list[int], k: int) -> int:
    n = len(nums)
    # dp[i][j]: the longest good subsequence that ends at index i and uses at most j switches.
    dp = [[1] * (k + 1) for _ in range(n)]
    for i in range(n):
        for p in range(i):
            for j in range(k + 1):
                if nums[p] == nums[i]:
                    dp[i][j] = max(dp[i][j], dp[p][j] + 1)
                elif j > 0:
                    dp[i][j] = max(dp[i][j], dp[p][j - 1] + 1)
    return max(dp[i][k] for i in range(n))
