def max_subarray_sum(nums: list[int], k: int) -> int:
    lowest = {0: 0}  # leftover -> lowest running total seen at a position with that leftover
    best = None
    prefix = 0  # the running total: the sum of the first `position` values
    for position in range(1, len(nums) + 1):
        prefix += nums[position - 1]
        leftover = position % k
        if leftover in lowest:
            before = lowest[leftover]
            total = prefix - before  # the best piece that ends here
            if best is None or total > best:
                best = total
            lowest[leftover] = min(before, prefix)
        else:
            lowest[leftover] = prefix
    return best
