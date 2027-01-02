def best_line(nums, lo, hi, pairs):
    # The best total on the straight row lo..hi-1, with at most `pairs` runs of two.
    # dp[k][r]: k pairs used so far, and the run that ends here has r positions.
    NEG = float('-inf')
    dp = [[NEG] * 3 for _ in range(pairs + 1)]
    dp[0][0] = 0
    for i in range(lo, hi):
        x = nums[i]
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
    last = len(nums) - 1
    # Each case settles position 0 and its neighbours: what is taken, the row still free, the pairs left for it.
    cases = [
        (0, 1, last + 1, 1),                         # 0 left out
        (nums[0], 2, last, 1),                       # 0 alone: 1 and last left out
        (nums[0] + nums[1], 3, last, 0),             # 0 and 1 are the pair: 2 and last left out
        (nums[0] + nums[last], 2, last - 1, 0),      # last and 0 are the pair: 1 and last - 1 left out
    ]
    best = 0
    for taken, lo, hi, pairs in cases:
        row_best = best_line(nums, lo, hi, pairs)
        total = taken + row_best
        best = max(best, total)
    return best
