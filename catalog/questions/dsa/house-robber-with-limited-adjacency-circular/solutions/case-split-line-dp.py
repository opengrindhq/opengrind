def best_line(seq, pairs):
    NEG = float('-inf')
    dp = [[NEG] * 3 for _ in range(pairs + 1)]
    dp[0][0] = 0
    for x in seq:
        nxt = [[NEG] * 3 for _ in range(pairs + 1)]
        for k in range(pairs + 1):
            for r in range(3):
                v = dp[k][r]
                if v == NEG:
                    continue
                nxt[k][0] = max(nxt[k][0], v)
                if r == 0:
                    nxt[k][1] = max(nxt[k][1], v + x)
                elif r == 1 and k < pairs:
                    nxt[k + 1][2] = max(nxt[k + 1][2], v + x)
        dp = nxt
    return max(max(row) for row in dp)


def max_circular_sum(nums: list[int]) -> int:
    n = len(nums)
    return max(
        best_line(nums[1:], 1),
        nums[0] + best_line(nums[2:n - 1], 1),
        nums[0] + nums[1] + best_line(nums[3:n - 1], 0),
        nums[0] + nums[n - 1] + best_line(nums[2:n - 2], 0),
    )
