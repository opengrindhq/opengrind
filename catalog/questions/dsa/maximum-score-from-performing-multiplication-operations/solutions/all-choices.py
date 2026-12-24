def maximum_score(nums, multipliers):
    def best(t, lo, hi):
        # The most that turns t, t + 1, ... can add when nums[lo..hi] is what is left.
        if t == len(multipliers):
            return 0
        front_gain = multipliers[t] * nums[lo]
        front_rest = best(t + 1, lo + 1, hi)
        front_total = front_gain + front_rest
        back_gain = multipliers[t] * nums[hi]
        back_rest = best(t + 1, lo, hi - 1)
        back_total = back_gain + back_rest
        total = max(front_total, back_total)
        return total

    return best(0, 0, len(nums) - 1)
