def combination_sum4(nums: list[int], target: int) -> int:
    # ways[t] counts the sequences that add up to t.
    ways = [1] + [0] * target
    for total in range(1, target + 1):
        for x in nums:
            if x <= total:
                ways[total] += ways[total - x]
    return ways[target]
