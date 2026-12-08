def maximum_score(nums, multipliers):
    def best(t, lo, hi):
        # t turns are done; nums[lo..hi] is what is left.
        if t == len(multipliers):
            return 0
        front = multipliers[t] * nums[lo] + best(t + 1, lo + 1, hi)
        back = multipliers[t] * nums[hi] + best(t + 1, lo, hi - 1)
        return max(front, back)

    return best(0, 0, len(nums) - 1)
