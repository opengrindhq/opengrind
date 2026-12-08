def predict_the_winner(nums):
    # Wrong on purpose: each player grabs the larger end on every turn, without looking ahead.
    left, right = 0, len(nums) - 1
    scores = [0, 0]
    turn = 0
    while left <= right:
        if nums[left] >= nums[right]:
            scores[turn] += nums[left]
            left += 1
        else:
            scores[turn] += nums[right]
            right -= 1
        turn = 1 - turn
    return scores[0] >= scores[1]
