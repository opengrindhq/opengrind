# Wrong on purpose: the one allowed flip is never used.
def find_max_ones(nums):
    best = 0
    run = 0
    for x in nums:
        run = run + 1 if x == 1 else 0
        best = max(best, run)
    return best
