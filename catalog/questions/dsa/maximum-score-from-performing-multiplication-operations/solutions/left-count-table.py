NEG = -(10 ** 18)


def maximum_score(nums, multipliers):
    n = len(nums)
    # best[i] is the top score so far when i of the turns took from the front.
    best = [0]
    for t, mult in enumerate(multipliers):
        nxt = [NEG] * (t + 2)
        for i in range(t + 1):
            front_value = nums[i]
            back = n - 1 - (t - i)  # t - i values are gone from the back.
            back_value = nums[back]
            after_front = best[i] + mult * front_value
            nxt[i + 1] = max(nxt[i + 1], after_front)
            after_back = best[i] + mult * back_value
            # The front way into nxt[i], if there is one, was written by the pass before.
            kept = max(nxt[i], after_back)
            nxt[i] = kept
        best = nxt
    top = max(best)
    return top
