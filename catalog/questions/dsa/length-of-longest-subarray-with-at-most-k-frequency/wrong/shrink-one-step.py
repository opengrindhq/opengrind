def max_subarray_length(nums: list[int], k: int) -> int:
    counts: dict[int, int] = {}
    left = 0
    best = 0
    for right, value in enumerate(nums):
        counts[value] = counts.get(value, 0) + 1
        if counts[value] > k:
            # Wrong on purpose: drops only one value, which may not be a copy of the value over k.
            counts[nums[left]] -= 1
            left += 1
        length = right - left + 1
        best = max(best, length)
    return best
