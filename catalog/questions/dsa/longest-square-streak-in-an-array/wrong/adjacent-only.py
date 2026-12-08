def longest_square_streak(nums: list[int]) -> int:
    # Wrong on purpose: the chain must sit in neighbouring positions of the list.
    best = -1
    for i in range(len(nums)):
        value, length = nums[i], 1
        for j in range(i + 1, len(nums)):
            if nums[j] != value * value:
                break
            value, length = nums[j], length + 1
        if length >= 2:
            best = max(best, length)
    return best
