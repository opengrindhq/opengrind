def maximum_value_sum(nums: list[int], k: int, edges: list[list[int]]) -> int:
    # Wrong on purpose: the cheapest give-back is looked for only among the nodes that gain.
    total = 0
    gains = 0
    cheapest_gain = None
    for x in nums:
        y = x ^ k
        if y > x:
            total += y
            gains += 1
            if cheapest_gain is None or y - x < cheapest_gain:
                cheapest_gain = y - x
        else:
            total += x
    if gains % 2 == 0:
        return total
    return total - cheapest_gain
