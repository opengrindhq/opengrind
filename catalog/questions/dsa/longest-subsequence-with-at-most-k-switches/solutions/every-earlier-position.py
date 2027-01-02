def longest_subsequence(nums: list[int], k: int) -> int:
    n = len(nums)
    # dp[i][j]: the longest subsequence that ends at position i and uses at most j switches.
    dp = [[1] * (k + 1) for _ in range(n)]
    for i in range(n):
        for p in range(i):
            for j in range(k + 1):
                if nums[p] == nums[i]:
                    length = dp[p][j] + 1
                elif j > 0:
                    length = dp[p][j - 1] + 1
                else:
                    continue
                dp[i][j] = max(dp[i][j], length)
    return max(dp[i][k] for i in range(n))
