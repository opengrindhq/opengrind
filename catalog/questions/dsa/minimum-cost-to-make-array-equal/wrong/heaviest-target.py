def min_cost(nums, cost):
    heaviest = max(range(len(cost)), key=lambda i: cost[i])
    target = nums[heaviest]
    return sum(weight * abs(value - target) for value, weight in zip(nums, cost))
