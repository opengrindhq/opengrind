def max_score_indices(nums: list[int]) -> list[int]:
    # Wrong on purpose: a tie with the best score is never added, so only the first best split survives.
    ones_right = sum(nums)
    zeros_left = 0
    best = -1
    splits = []
    for i in range(len(nums) + 1):
        score = zeros_left + ones_right
        if score > best:
            best, splits = score, [i]
        if i < len(nums):
            if nums[i] == 0:
                zeros_left += 1
            else:
                ones_right -= 1
    return splits
