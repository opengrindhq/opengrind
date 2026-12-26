def minimum_subarray_length(nums, k):
    best = -1
    n = len(nums)
    for start in range(n):
        current = 0
        for end in range(start, n):
            current |= nums[end]
            if current >= k:
                length = end - start + 1
                if best == -1 or length < best:
                    best = length
                # The OR never falls as the run grows, so this is the shortest good run from this start.
                break
    return best
