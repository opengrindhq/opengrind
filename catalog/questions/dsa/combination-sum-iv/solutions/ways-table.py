def combination_sum4(nums: list[int], target: int) -> int:
    # ways[t] counts the sequences that add up to t. The empty sequence is the one way to make 0.
    ways = [1] + [0] * target
    for total in range(1, target + 1):
        count = 0
        for x in nums:
            if x <= total:
                count += ways[total - x]  # x goes first, the rest makes total - x
        ways[total] = count
    return ways[target]
