from math import gcd


def max_score(nums: list[int]) -> int:
    size = len(nums)
    full = (1 << size) - 1
    # dp[mask] is the best score once the numbers in mask are removed, or -1 if no game reaches that mask.
    dp = [-1] * (1 << size)
    dp[0] = 0
    for mask in range(full):
        if dp[mask] < 0:
            continue
        turn = bin(mask).count("1") // 2 + 1
        for i in range(size):
            if (mask >> i) & 1:
                continue
            for j in range(i + 1, size):
                if (mask >> j) & 1:
                    continue
                nxt = mask | (1 << i) | (1 << j)
                common = gcd(nums[i], nums[j])
                gain = turn * common
                score = dp[mask] + gain
                dp[nxt] = kept = max(dp[nxt], score)
    return dp[full]
