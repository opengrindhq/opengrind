def minimum_cost(nums: list[int]) -> int:
    n = len(nums)
    best = float("inf")
    for i in range(1, n - 1):        # where the second piece starts
        for j in range(i + 1, n):    # where the third piece starts
            total = nums[0] + nums[i] + nums[j]
            best = min(best, total)
    return best
