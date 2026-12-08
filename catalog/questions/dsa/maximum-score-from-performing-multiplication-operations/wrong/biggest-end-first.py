def maximum_score(nums, multipliers):
    # Wrong on purpose: takes whichever end holds the larger value, ignoring what the multiplier does to its sign.
    lo, hi, score = 0, len(nums) - 1, 0
    for mult in multipliers:
        if nums[lo] >= nums[hi]:
            score += mult * nums[lo]
            lo += 1
        else:
            score += mult * nums[hi]
            hi -= 1
    return score
