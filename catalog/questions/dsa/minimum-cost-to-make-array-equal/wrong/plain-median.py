def min_cost(nums, cost):
    ordered = sorted(nums)
    target = ordered[len(ordered) // 2]
    return sum(weight * abs(value - target) for value, weight in zip(nums, cost))
