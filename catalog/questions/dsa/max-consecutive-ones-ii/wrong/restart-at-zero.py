# Wrong on purpose: a second zero restarts the window at that zero.
def find_max_ones(nums):
    left = 0
    zeros = 0
    best = 0
    for right, value in enumerate(nums):
        if value == 0:
            zeros += 1
            if zeros > 1:
                left = right
                zeros = 1
        length = right - left + 1
        best = max(best, length)
    return best
