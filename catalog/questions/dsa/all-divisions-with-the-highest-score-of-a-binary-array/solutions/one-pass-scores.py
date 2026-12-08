def max_score_indices(nums: list[int]) -> list[int]:
    ones_right = sum(nums)  # ones in the right part; every element starts there
    zeros_left = 0  # zeros in the left part, which starts empty
    best = -1
    splits = []
    for i in range(len(nums) + 1):
        score = zeros_left + ones_right
        if score > best:
            best, splits = score, [i]
        elif score == best:
            splits.append(i)
        if i < len(nums):
            if nums[i] == 0:
                zeros_left += 1
            else:
                ones_right -= 1
    return splits
