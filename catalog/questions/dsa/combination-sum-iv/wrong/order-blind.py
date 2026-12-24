def combination_sum4(nums: list[int], target: int) -> int:
    # Wrong on purpose: numbers on the outside, totals inside, so each set is counted once.
    ways = [1] + [0] * target
    for x in nums:
        for total in range(x, target + 1):
            before = ways[total]
            rest = total - x
            added = ways[rest]
            ways[total] = before + added
    return ways[target]
