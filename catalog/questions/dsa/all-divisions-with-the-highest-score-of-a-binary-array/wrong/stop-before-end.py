def max_score_indices(nums: list[int]) -> list[int]:
    # Wrong on purpose: the loop stops one short, so the split at the end of the array is never scored.
    ones_right = sum(nums)
    zeros_left = 0
    best = -1
    splits = []
    for i in range(len(nums)):
        score = zeros_left + ones_right
        if score > best:
            best, splits = score, [i]
        elif score == best:
            splits.append(i)
        if nums[i] == 0:
            zeros_left += 1
        else:
            ones_right -= 1
    return splits
