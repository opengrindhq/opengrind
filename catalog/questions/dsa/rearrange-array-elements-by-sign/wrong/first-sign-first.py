def rearrange_array(nums: list[int]) -> list[int]:
    # Wrong on purpose: the output starts with whichever sign the input starts with.
    positives = [x for x in nums if x > 0]
    negatives = [x for x in nums if x < 0]
    first, second = (positives, negatives) if nums[0] > 0 else (negatives, positives)
    result = []
    for a, b in zip(first, second):
        result.append(a)
        result.append(b)
    return result
