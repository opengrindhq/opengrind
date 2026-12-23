def longest_subarray_with_sum(nums, k):
    first = {0: -1}  # each running total, with the first position it appeared at
    total = 0
    best = 0
    for i, value in enumerate(nums):
        total += value
        need = total - k  # the total just before a run that ends here and sums to k
        before = first.get(need, i)  # not seen: i itself, so the length is 0
        length = i - before
        best = max(best, length)
        first.setdefault(total, i)  # keep the first position, never a later one
    return best
