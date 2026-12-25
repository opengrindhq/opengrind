def maximum_count(nums: list[int]) -> int:
    # Wrong on purpose: it stops reading at the first zero, as if it were the end of the list.
    positives = 0
    negatives = 0
    for value in nums:
        if value == 0:
            break
        if value > 0:
            positives += 1
        else:
            negatives += 1
    return max(positives, negatives)
