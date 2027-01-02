def minimum_time(nums1, nums2, x):
    n = len(nums1)
    total_start = sum(nums1)
    total_step = sum(nums2)
    items = sorted(zip(nums2, nums1))  # smallest step first, so bigger steps take later seconds

    # saving[t]: the most that resets at seconds 1 to t can remove, using the values so far.
    saving = [0] * (n + 1)
    for used, (step, start) in enumerate(items, 1):
        for second in range(used, 0, -1):  # downward, so each value is reset at most once
            skip = saving[second]
            before = saving[second - 1]
            reached = start + step * second  # what this value has grown to at that second
            take = before + reached
            saving[second] = max(skip, take)

    # More seconds can make the total worse, so look at every one, earliest first.
    for seconds in range(n + 1):
        grown = total_start + seconds * total_step
        removed = saving[seconds]
        lowest = grown - removed
        if lowest <= x:
            return seconds
    return -1
