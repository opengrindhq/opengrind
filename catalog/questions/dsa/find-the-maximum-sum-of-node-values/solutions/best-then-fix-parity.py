def maximum_value_sum(nums: list[int], k: int, edges: list[list[int]]) -> int:
    total = 0
    gains = 0
    cheapest_change = None
    for x in nums:
        y = x ^ k
        total += max(x, y)
        if y > x:
            gains += 1
        change = abs(y - x)
        if cheapest_change is None or change < cheapest_change:
            cheapest_change = change
    if gains % 2 == 0:
        return total
    # One node has to take its smaller value; the smallest gap costs the least.
    answer = total - cheapest_change
    return answer
