def max_subarray_length(nums: list[int], k: int) -> int:
    counts: dict[int, int] = {}
    left = 0
    best = 0
    for right, value in enumerate(nums):
        counts[value] = counts.get(value, 0) + 1
        # Only the value just added can be over k, so drop from the left until it is back to k.
        while counts[value] > k:
            counts[nums[left]] -= 1
            left += 1
        length = right - left + 1
        best = max(best, length)
    return best
