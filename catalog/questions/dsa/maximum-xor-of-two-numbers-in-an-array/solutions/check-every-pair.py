def find_maximum_xor(nums):
    best = 0
    for i in range(len(nums)):
        for j in range(i, len(nums)):
            best = max(best, nums[i] ^ nums[j])
    return best
