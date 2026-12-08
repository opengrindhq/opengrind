def maximum_score(nums, multipliers):
    # Wrong on purpose: each turn takes the end whose product with this turn's multiplier is larger, ignoring later turns.
    lo, hi, score = 0, len(nums) - 1, 0
    for mult in multipliers:
        if mult * nums[lo] >= mult * nums[hi]:
            score += mult * nums[lo]
            lo += 1
        else:
            score += mult * nums[hi]
            hi -= 1
    return score
