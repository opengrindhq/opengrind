def maximum_score(nums, multipliers):
    # Wrong on purpose: each turn takes the end whose product with this turn's multiplier is larger, ignoring later turns.
    lo, hi, score = 0, len(nums) - 1, 0
    for mult in multipliers:
        front_gain = mult * nums[lo]
        back_gain = mult * nums[hi]
        if front_gain >= back_gain:
            score += front_gain
            lo += 1
        else:
            score += back_gain
            hi -= 1
    return score
