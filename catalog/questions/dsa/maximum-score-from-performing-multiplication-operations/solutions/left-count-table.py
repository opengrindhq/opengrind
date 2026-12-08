NEG = -(10 ** 18)


def maximum_score(nums, multipliers):
    n = len(nums)
    # best[i] is the top score so far when i of the turns took from the front.
    best = [0]
    for t, mult in enumerate(multipliers):
        nxt = [NEG] * (t + 2)
        for i in range(t + 1):
            nxt[i + 1] = max(nxt[i + 1], best[i] + mult * nums[i])
            nxt[i] = max(nxt[i], best[i] + mult * nums[n - 1 - (t - i)])
        best = nxt
    return max(best)
