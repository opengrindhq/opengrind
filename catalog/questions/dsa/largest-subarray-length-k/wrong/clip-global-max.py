def largest_subarray(nums: list[int], k: int) -> list[int]:
    # Wrong on purpose: start at the overall largest value, clipped to the last valid start.
    n = len(nums)
    start = max(range(n), key=lambda i: nums[i])
    start = min(start, n - k)
    return nums[start:start + k]
