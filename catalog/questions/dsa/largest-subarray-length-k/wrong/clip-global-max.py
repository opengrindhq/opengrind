def largest_subarray(nums: list[int], k: int) -> list[int]:
    # Wrong on purpose: start at the overall largest value, clipped to the last valid start.
    last = len(nums) - k
    start = 0
    for i in range(1, len(nums)):
        if nums[i] > nums[start]:
            start = i
    if start > last:
        start = last
    return nums[start:start + k]
