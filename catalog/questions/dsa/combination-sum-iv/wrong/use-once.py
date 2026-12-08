def combination_sum4(nums: list[int], target: int) -> int:
    # Wrong on purpose: each number may be used at most once, as in a 0/1 knapsack.
    ways = [1] + [0] * target
    for x in nums:
        for total in range(target, x - 1, -1):
            ways[total] += ways[total - x]
    return ways[target]
