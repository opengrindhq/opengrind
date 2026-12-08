def min_cost_to_level(nums, cost1, cost2):
    n = len(nums)
    low, high = min(nums), max(nums)
    total = sum(nums)

    def cost(target):
        need = n * target - total
        biggest = target - low
        if cost2 >= 2 * cost1:
            return need * cost1
        pairs = min(need // 2, need - biggest)
        return need * cost1 - pairs * (2 * cost1 - cost2)

    targets = {high, high + 1, high + 2}
    if n >= 3:
        k = total - 2 * low
        boundary = max(high, -((-k) // (n - 2)))
        targets |= {boundary - 1, boundary, boundary + 1, boundary + 2}
    return min(cost(t) for t in targets if t >= high) % 1000000007
