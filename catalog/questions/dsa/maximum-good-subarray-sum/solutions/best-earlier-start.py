def maximum_subarray_sum(nums: list[int], k: int) -> int:
    lowest = {}  # each value a run can start with, and the lowest running total just before such a start
    prefix = 0  # the running total
    best = None
    for x in nums:
        for partner in (x - k, x + k):
            if partner in lowest:
                before = lowest[partner]
                total = prefix + x - before  # the sum of the run from that start to here
                if best is None or total > best:
                    best = total
        if x not in lowest or prefix < lowest[x]:
            lowest[x] = prefix
        prefix += x
    return 0 if best is None else best
