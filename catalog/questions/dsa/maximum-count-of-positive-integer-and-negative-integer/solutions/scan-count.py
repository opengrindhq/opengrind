def maximum_count(nums: list[int]) -> int:
    positives = 0
    negatives = 0
    for value in nums:
        if value > 0:
            positives += 1
        elif value < 0:
            negatives += 1
    return max(positives, negatives)
