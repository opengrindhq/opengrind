def max_subarray_sum(nums: list[int], k: int) -> int:
    # Wrong on purpose: one smallest running total for every leftover, so pieces whose length is not a multiple of k get in.
    prefix = [0]
    for x in nums:
        prefix.append(prefix[-1] + x)
    best = None
    lowest = None
    for end in range(k, len(prefix)):
        start_value = prefix[end - k]
        if lowest is None or start_value < lowest:
            lowest = start_value
        total = prefix[end] - lowest
        if best is None or total > best:
            best = total
    return best
