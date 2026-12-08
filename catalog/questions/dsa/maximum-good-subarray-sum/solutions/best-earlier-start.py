def maximum_subarray_sum(nums: list[int], k: int) -> int:
    lowest = {}  # value -> smallest running total seen just before an element with that value
    prefix = 0
    best = None
    for x in nums:
        for partner in (x - k, x + k):
            if partner in lowest:
                total = prefix + x - lowest[partner]
                if best is None or total > best:
                    best = total
        if x not in lowest or prefix < lowest[x]:
            lowest[x] = prefix
        prefix += x
    return 0 if best is None else best
