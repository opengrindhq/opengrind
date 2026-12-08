def minimum_subarray_length(nums: list[int], k: int) -> int:
    best = -1
    for start in range(len(nums)):
        value = 0
        for end in range(start, len(nums)):
            value |= nums[end]
            if value >= k:
                length = end - start + 1
                if best == -1 or length < best:
                    best = length
                break
    return best
