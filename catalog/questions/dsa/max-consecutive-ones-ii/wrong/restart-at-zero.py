# Wrong on purpose: a second zero restarts the window at that zero.
def find_max_ones(nums):
    left = 0
    zeros = 0
    best = 0
    for right, x in enumerate(nums):
        if x == 0:
            zeros += 1
            if zeros > 1:
                left = right
                zeros = 1
        best = max(best, right - left + 1)
    return best
