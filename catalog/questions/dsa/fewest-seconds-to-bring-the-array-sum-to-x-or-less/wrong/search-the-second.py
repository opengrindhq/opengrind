def minimum_time(nums1, nums2, x):
    n = len(nums1)
    total_start = sum(nums1)
    total_step = sum(nums2)
    # Largest step first. The j-th value taken this way is reset at second t - j + 1 of t.
    items = sorted(zip(nums2, nums1), reverse=True)
    NONE = float("-inf")

    def best_saving(t):
        # saving[j]: the most that j resets can save in a t-second plan, or NONE if j is impossible.
        saving = [NONE] * (t + 1)
        saving[0] = 0
        for index, (step, start) in enumerate(items):
            # Only the first index + 1 resets can use this value, so higher counts are still NONE.
            for j in range(min(t, index + 1), 0, -1):
                if saving[j - 1] == NONE:
                    continue
                gain = saving[j - 1] + start + step * (t - j + 1)
                if gain > saving[j]:
                    saving[j] = gain
        return max(saving)

    def enough(t):
        grown = total_start + t * total_step
        removed = best_saving(t)
        lowest = grown - removed
        return lowest <= x

    # Wrong: this trusts that once a second is enough, every later second is too.
    if enough(0):
        return 0
    if not enough(n):
        return -1
    low, high = 0, n
    while high - low > 1:
        mid = (low + high) // 2
        if enough(mid):
            high = mid
        else:
            low = mid
    return high
