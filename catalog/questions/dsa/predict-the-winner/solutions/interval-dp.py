def predict_the_winner(nums):
    n = len(nums)
    # best[left] is the most the player to move can get ahead on nums[left..left + length - 1].
    best = list(nums)
    for length in range(2, n + 1):
        for left in range(n - length + 1):
            right = left + length - 1
            # Take an end; the opponent then plays on the rest, so subtract their best lead there.
            best[left] = max(nums[left] - best[left + 1], nums[right] - best[left])
    return best[0] >= 0
