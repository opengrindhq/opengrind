def maximum_subarray_sum(nums: list[int], k: int) -> int:
    # Wrong on purpose: remembers only the first start that had each value.
    first = {}
    prefix = 0
    best = None
    for x in nums:
        for partner in (x - k, x + k):
            if partner in first:
                before = first[partner]
                total = prefix + x - before
                if best is None or total > best:
                    best = total
        if x not in first:
            first[x] = prefix
        prefix += x
    return 0 if best is None else best
