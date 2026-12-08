def largest_subarray(nums: list[int], k: int) -> list[int]:
    n = len(nums)
    best = 0
    for i in range(1, n - k + 1):
        if nums[i] > nums[best]:
            best = i
    return nums[best:best + k]
