def minimum_subarray_length(nums, k):
    # Wrong on purpose: adds the numbers instead of OR-ing them.
    best = -1
    n = len(nums)
    for start in range(n):
        total = 0
        for end in range(start, n):
            total += nums[end]
            if total >= k:
                length = end - start + 1
                if best == -1 or length < best:
                    best = length
                break
    return best
