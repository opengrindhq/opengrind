def rearrange_array(nums: list[int]) -> list[int]:
    positives = []
    negatives = []
    for i in range(len(nums)):
        if nums[i] > 0:
            positives.append(nums[i])
        else:
            negatives.append(nums[i])
    result = []
    # The counts are equal, so both lists run out together, and the positive always comes first.
    for k in range(len(positives)):
        result.append(positives[k])
        result.append(negatives[k])
    return result
