def find_maximum_xor(nums):
    best = 0
    for i in range(len(nums)):
        for j in range(i, len(nums)):
            value = nums[i] ^ nums[j]  # a 1 in every place where the two numbers differ
            best = max(best, value)
    return best
