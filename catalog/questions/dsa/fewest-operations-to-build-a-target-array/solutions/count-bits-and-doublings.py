def min_operations(nums):
    adds = 0
    longest = 0
    for x in nums:
        adds += bin(x).count("1")
        longest = max(longest, x.bit_length())
    # Doubling acts on the whole array, so only the longest number sets how many doublings are needed.
    doublings = max(longest - 1, 0)
    return adds + doublings
