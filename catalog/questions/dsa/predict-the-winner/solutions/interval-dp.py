def predict_the_winner(nums):
    n = len(nums)
    # best[left] is how far ahead the player to move can finish on nums[left..left + length - 1].
    best = list(nums)
    for length in range(2, n + 1):
        for left in range(n - length + 1):
            right = left + length - 1
            # Both reads are stretches one number shorter, where the other player moves first.
            after_left = best[left + 1]
            after_right = best[left]
            take_left = nums[left] - after_left
            take_right = nums[right] - after_right
            best[left] = max(take_left, take_right)
    return best[0] >= 0
