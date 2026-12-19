def missing_number(nums):
    result = len(nums)  # n: the one number from 0 to n that is no index
    for i, v in enumerate(nums):
        result ^= i ^ v  # a number met twice cancels itself out
    return result
