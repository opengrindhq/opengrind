def minimum_difference(nums: list[int], k: int) -> int:
    if k <= 1:
        return 0
    nums.sort()
    best = nums[k - 1] - nums[0]
    for i in range(1, len(nums) - k + 1):
        end = i + k - 1
        spread = nums[end] - nums[i]
        if spread < best:
            best = spread
    return best
