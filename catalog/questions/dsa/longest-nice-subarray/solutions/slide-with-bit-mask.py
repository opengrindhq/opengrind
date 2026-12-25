def longest_nice_subarray(nums):
    best = 0
    left = 0
    used = 0  # every bit that some value in the window has
    for right, x in enumerate(nums):
        clash = used & x
        while clash:
            used ^= nums[left]  # the window's values share no bits, so only the leftmost value's bits go
            left += 1
            clash = used & x
        used |= x
        length = right - left + 1
        best = max(best, length)
    return best
