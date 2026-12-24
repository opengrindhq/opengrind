def predict_the_winner(nums):
    def lead(left, right):
        # How far ahead the player to move can finish on nums[left..right], trying every line of play.
        if left == right:
            return nums[left]
        after_left = lead(left + 1, right)  # the other player's lead once the left end is gone
        take_left = nums[left] - after_left
        after_right = lead(left, right - 1)
        take_right = nums[right] - after_right
        best = max(take_left, take_right)
        return best

    return lead(0, len(nums) - 1) >= 0
