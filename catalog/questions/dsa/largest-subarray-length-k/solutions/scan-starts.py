def largest_subarray(nums: list[int], k: int) -> list[int]:
    last = len(nums) - k  # the last start with room for k numbers
    best = 0
    for start in range(1, last + 1):
        # No value repeats, so the first numbers of two windows always differ.
        if nums[start] > nums[best]:
            best = start
    return nums[best:best + k]
