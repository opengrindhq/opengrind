def max_dot_product(nums1: list[int], nums2: list[int]) -> int:
    n, m = len(nums1), len(nums2)
    none = -10**18  # an empty beginning holds no pair, so it has no score
    # dp[i][j]: the best score using the first i values of nums1 and the first j of nums2.
    dp = [[none] * (m + 1) for _ in range(n + 1)]
    for i in range(1, n + 1):
        x = nums1[i - 1]
        for j in range(1, m + 1):
            y = nums2[j - 1]
            diag, up, left = dp[i - 1][j - 1], dp[i - 1][j], dp[i][j - 1]
            # Pair x with y. Add the best score before both, or nothing if that score is negative.
            product = x * y
            before = max(0, diag)
            pair = product + before
            # Or leave out x (up), or leave out y (left).
            dp[i][j] = max(up, left, pair)
    return dp[n][m]
