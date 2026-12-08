def max_dot_product(nums1: list[int], nums2: list[int]) -> int:
    n, m = len(nums1), len(nums2)
    none = -10**18  # no non-empty choice fits in an empty prefix
    dp = [[none] * (m + 1) for _ in range(n + 1)]
    for i in range(1, n + 1):
        for j in range(1, m + 1):
            # Pair the last values: add them to the best earlier score, or start fresh if that is negative.
            pair = nums1[i - 1] * nums2[j - 1] + max(0, dp[i - 1][j - 1])
            dp[i][j] = max(dp[i - 1][j], dp[i][j - 1], pair)
    return dp[n][m]
