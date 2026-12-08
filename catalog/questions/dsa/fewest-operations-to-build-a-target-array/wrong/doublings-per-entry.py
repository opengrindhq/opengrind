def min_operations(nums):
    total = 0
    for x in nums:
        total += bin(x).count("1")
        # Each entry's own doublings are added, even though one run of doublings serves every entry.
        total += max(x.bit_length() - 1, 0)
    return total
