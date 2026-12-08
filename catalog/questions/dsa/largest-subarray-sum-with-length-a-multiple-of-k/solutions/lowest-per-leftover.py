def max_subarray_sum(nums: list[int], k: int) -> int:
    lowest = {0: 0}
    best = None
    prefix = 0
    for position in range(1, len(nums) + 1):
        prefix += nums[position - 1]
        leftover = position % k
        if leftover in lowest:
            total = prefix - lowest[leftover]
            if best is None or total > best:
                best = total
            lowest[leftover] = min(lowest[leftover], prefix)
        else:
            lowest[leftover] = prefix
    return best
