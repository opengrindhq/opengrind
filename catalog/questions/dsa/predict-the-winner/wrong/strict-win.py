def predict_the_winner(nums):
    # Wrong on purpose: the table is right, but a tie is counted as a loss for the first player.
    n = len(nums)
    best = list(nums)
    for length in range(2, n + 1):
        for left in range(n - length + 1):
            right = left + length - 1
            best[left] = max(nums[left] - best[left + 1], nums[right] - best[left])
    return best[0] > 0
