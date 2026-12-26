def max_subarray_length(nums: list[int], k: int) -> int:
    best = 0
    for start in range(len(nums)):
        counts: dict[int, int] = {}
        for end in range(start, len(nums)):
            value = nums[end]
            counts[value] = counts.get(value, 0) + 1
            if counts[value] > k:
                break
            length = end - start + 1
            best = max(best, length)
    return best
