def maximum_unique_subarray(nums):
    inside = set()
    left = 0
    total = 0
    best = 0
    for right, x in enumerate(nums):
        # Drop values from the front until the old copy of x is gone.
        while x in inside:
            gone = nums[left]
            inside.remove(gone)
            total -= gone
            left += 1
        inside.add(x)
        total += x
        best = max(best, total)
    return best
