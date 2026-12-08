def min_cost(nums, cost):
    best = None
    for target in set(nums):
        total = sum(weight * abs(value - target) for value, weight in zip(nums, cost))
        if best is None or total < best:
            best = total
    return best
