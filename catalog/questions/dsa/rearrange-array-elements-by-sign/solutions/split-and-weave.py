def rearrange_array(nums: list[int]) -> list[int]:
    positives = [x for x in nums if x > 0]
    negatives = [x for x in nums if x < 0]
    result = []
    # The counts are equal, so both lists run out together, and the positive always comes first.
    for positive, negative in zip(positives, negatives):
        result.append(positive)
        result.append(negative)
    return result
