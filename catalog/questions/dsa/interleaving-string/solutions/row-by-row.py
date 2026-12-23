def is_interleave(s1, s2, s3):
    m, n = len(s1), len(s2)
    if m + n != len(s3):
        return False
    # dp[j]: can the first i letters of s1 and the first j letters of s2 make the first i + j letters of s3?
    dp = [False] * (n + 1)
    dp[0] = True
    for j in range(1, n + 1):
        letter, s2_letter = s3[j - 1], s2[j - 1]
        dp[j] = dp[j - 1] and s2_letter == letter
    for i in range(1, m + 1):
        letter, s1_letter = s3[i - 1], s1[i - 1]
        dp[0] = dp[0] and s1_letter == letter
        for j in range(1, n + 1):
            letter, s2_letter = s3[i + j - 1], s2[j - 1]
            above, left = dp[j], dp[j - 1]  # dp[j] still holds the row above, dp[j - 1] already this row
            from_s1 = above and s1_letter == letter
            from_s2 = left and s2_letter == letter
            dp[j] = from_s1 or from_s2
    return dp[n]
