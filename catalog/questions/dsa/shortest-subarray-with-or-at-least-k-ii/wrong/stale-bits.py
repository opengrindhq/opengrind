def minimum_subarray_length(nums, k):
    # Wrong on purpose: never takes a number's bits back out when the left end moves past it.
    best = -1
    left = 0
    current = 0
    for right, x in enumerate(nums):
        current |= x
        while left <= right and current >= k:
            length = right - left + 1
            if best == -1 or length < best:
                best = length
            left += 1
    return best
