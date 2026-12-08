def min_operations(nums, k):
    # Wrong on purpose: aims the XOR at zero instead of k.
    x = 0
    for v in nums:
        x ^= v
    return bin(x).count("1")
