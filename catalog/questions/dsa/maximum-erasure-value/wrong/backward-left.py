def maximum_unique_subarray(nums):
    # Wrong on purpose: the start jumps to just after the last repeat, even when that is earlier than the start.
    last = {}
    prefix = [0]
    for x in nums:
        prefix.append(prefix[-1] + x)
    left = 0
    best = 0
    for right, x in enumerate(nums):
        if x in last:
            left = last[x] + 1
        last[x] = right
        best = max(best, prefix[right + 1] - prefix[left])
    return best
