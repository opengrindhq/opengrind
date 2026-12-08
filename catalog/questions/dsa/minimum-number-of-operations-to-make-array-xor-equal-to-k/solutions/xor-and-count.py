def min_operations(nums, k):
    diff = k
    for x in nums:
        diff ^= x
    return bin(diff).count("1")
