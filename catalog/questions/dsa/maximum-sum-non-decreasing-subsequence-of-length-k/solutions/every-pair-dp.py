def max_sum_of_length_k(nums: list[int], k: int) -> int:
    n = len(nums)
    # dp[i][l] is the best sum of a non-decreasing run of length l that ends at index i.
    dp = [[None] * (k + 1) for _ in range(n)]
    best = None
    for i in range(n):
        dp[i][1] = nums[i]
        for j in range(i):
            if nums[j] <= nums[i]:
                for l in range(2, k + 1):
                    if dp[j][l - 1] is not None:
                        cand = dp[j][l - 1] + nums[i]
                        if dp[i][l] is None or cand > dp[i][l]:
                            dp[i][l] = cand
        if dp[i][k] is not None and (best is None or dp[i][k] > best):
            best = dp[i][k]
    return -1 if best is None else best
