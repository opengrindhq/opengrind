def max_subarray_length(nums: list[int], k: int) -> int:
    best = 0
    for start in range(len(nums)):
        counts: dict[int, int] = {}
        for end in range(start, len(nums)):
            value = nums[end]
            counts[value] = counts.get(value, 0) + 1
            if counts[value] > k:
                break
            best = max(best, end - start + 1)
    return best
