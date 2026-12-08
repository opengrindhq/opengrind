def maximum_unique_subarray(nums):
    inside = set()
    left = 0
    total = 0
    best = 0
    for x in nums:
        # Drop values from the front until the new one no longer repeats inside the run.
        while x in inside:
            inside.remove(nums[left])
            total -= nums[left]
            left += 1
        inside.add(x)
        total += x
        best = max(best, total)
    return best
