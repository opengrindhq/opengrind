def subsets(nums):
    result = [[]]
    for num in nums:
        copies = [subset + [num] for subset in result]  # new lists, so the kept subsets don't change
        result += copies
    return result
