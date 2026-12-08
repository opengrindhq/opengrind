def max_score(lengths: list[int], k: int, m: int) -> int:
    n = len(lengths)
    dp = [0] * (n + 1)
    for j in range(1, n + 1):
        best = None
        width = -1
        for i in range(j - 1, -1, -1):
            # adding word i to the line adds its length and one space
            width += lengths[i] + 1
            if width > k:
                break
            score = 1 if k - width <= m else -1
            cand = dp[i] + score
            if best is None or cand > best:
                best = cand
        dp[j] = best
    return dp[n]
