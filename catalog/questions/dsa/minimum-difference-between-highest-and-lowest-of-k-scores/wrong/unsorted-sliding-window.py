def minimum_difference(nums: list[int], k: int) -> int:
    # Wrong on purpose: slides window without sorting nums first.
    if k <= 1:
        return 0
    best = float("inf")
    for i in range(len(nums) - k + 1):
        window = nums[i : i + k]
        best = min(best, max(window) - min(window))
    return int(best)
