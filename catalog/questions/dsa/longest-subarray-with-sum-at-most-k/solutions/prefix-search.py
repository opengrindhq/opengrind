from bisect import bisect_left


def longest_subarray_sum_at_most_k(nums: list[int], k: int) -> int:
    # The run nums[start:end] sums to the total at end minus the total at start.
    best = 0
    total = 0
    values = [0]  # kept totals, each higher than every total before it, so sorted
    starts = [0]  # the start position for each kept total
    for end, x in enumerate(nums, 1):
        total += x
        target = total - k  # the total at the start must be at least this
        pos = bisect_left(values, target)  # the earliest kept start that is high enough
        length = 0
        if pos < len(values):
            start = starts[pos]
            length = end - start
        best = max(best, length)
        if total > values[-1]:
            values.append(total)
            starts.append(end)
    return best
