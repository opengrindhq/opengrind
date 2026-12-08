def maximum_subarray_sum(nums: list[int], k: int) -> int:
    # Wrong on purpose: only the value k below an element is looked for, never the value k above.
    lowest = {}
    prefix = 0
    best = None
    for x in nums:
        if x - k in lowest:
            total = prefix + x - lowest[x - k]
            if best is None or total > best:
                best = total
        if x not in lowest or prefix < lowest[x]:
            lowest[x] = prefix
        prefix += x
    return 0 if best is None else best
