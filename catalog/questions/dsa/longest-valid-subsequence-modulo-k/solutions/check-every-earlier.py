def maximum_length(nums: list[int], k: int) -> int:
    best = 1
    for target in range(k):
        # dp[i]: the longest valid subsequence with this target that ends at position i.
        dp = [1] * len(nums)
        for i in range(len(nums)):
            for j in range(i):
                if (nums[j] + nums[i]) % k == target and dp[j] + 1 > dp[i]:
                    dp[i] = dp[j] + 1
        best = max(best, max(dp))
    return best
