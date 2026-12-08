def subsets(nums):
    # Wrong on purpose: a zero is treated as missing, so no subset ever gets it.
    result = [[]]
    for num in nums:
        result += [subset + [num] for subset in result if num]
    return result
