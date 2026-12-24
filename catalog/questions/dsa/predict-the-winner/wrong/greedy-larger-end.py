def predict_the_winner(nums):
    # Wrong on purpose: each player grabs the larger end on every turn, without looking ahead.
    left, right = 0, len(nums) - 1
    scores = [0, 0]
    turn = 0
    while left <= right:
        taken_at = left if nums[left] >= nums[right] else right
        taken = nums[taken_at]
        scores[turn] += taken
        if taken_at == left:
            left += 1
        else:
            right -= 1
        turn = 1 - turn
    return scores[0] >= scores[1]
