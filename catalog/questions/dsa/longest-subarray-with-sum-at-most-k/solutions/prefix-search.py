from bisect import bisect_left


def longest_subarray_sum_at_most_k(nums: list[int], k: int) -> int:
    # A subarray nums[start:end] sums to total_end minus total_start.
    best = 0
    total = 0
    values = [0]   # earlier totals, each larger than all before it, so sorted
    starts = [0]   # the start position for each value
    for end, x in enumerate(nums, 1):
        total += x
        pos = bisect_left(values, total - k)
        if pos < len(values):
            best = max(best, end - starts[pos])
        if total > values[-1]:
            values.append(total)
            starts.append(end)
    return best
