def longest_nice_subarray(nums):
    best = 0
    left = 0
    used = 0  # The bits of the window. Its values share no bits, so XOR removes one value's bits exactly.
    for right, x in enumerate(nums):
        while used & x:
            used ^= nums[left]
            left += 1
        used |= x
        best = max(best, right - left + 1)
    return best
