def maximum_count(nums: list[int]) -> int:
    # Wrong on purpose: zero is counted as positive.
    negatives = sum(1 for v in nums if v < 0)
    positives = sum(1 for v in nums if v >= 0)
    return max(negatives, positives)
