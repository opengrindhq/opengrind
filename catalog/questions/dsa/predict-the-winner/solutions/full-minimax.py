def predict_the_winner(nums):
    def lead(lo, hi):
        # Most the player to move can get ahead on nums[lo..hi], searching every line of play.
        if lo == hi:
            return nums[lo]
        return max(nums[lo] - lead(lo + 1, hi), nums[hi] - lead(lo, hi - 1))

    return lead(0, len(nums) - 1) >= 0
