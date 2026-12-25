def maximum_subarray_sum(nums: list[int], k: int) -> int:
    # Wrong on purpose: only the value k below a value is looked for, never the value k above it.
    lowest = {}
    prefix = 0
    best = None
    for x in nums:
        if x - k in lowest:
            before = lowest[x - k]
            total = prefix + x - before
            if best is None or total > best:
                best = total
        if x not in lowest or prefix < lowest[x]:
            lowest[x] = prefix
        prefix += x
    return 0 if best is None else best
