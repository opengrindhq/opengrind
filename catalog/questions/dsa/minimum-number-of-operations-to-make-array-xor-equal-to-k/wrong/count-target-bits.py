def min_operations(nums, k):
    # Wrong on purpose: counts the 1s of k and ignores what the array already XORs to.
    return bin(k).count("1")
