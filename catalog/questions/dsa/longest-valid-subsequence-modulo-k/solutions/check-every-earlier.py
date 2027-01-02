def maximum_length(nums: list[int], k: int) -> int:
    best = 1
    for target in range(k):
        # dp[i]: the longest valid subsequence with this target that ends at position i.
        dp = [1] * len(nums)
        for i in range(len(nums)):
            length = 1  # the value alone
            previous = -1  # where the value before it stands, or -1
            for j in range(i):
                if (nums[j] + nums[i]) % k == target and dp[j] + 1 > length:
                    length = dp[j] + 1
                    previous = j
            dp[i] = length
        best = max(best, max(dp))
    return best
