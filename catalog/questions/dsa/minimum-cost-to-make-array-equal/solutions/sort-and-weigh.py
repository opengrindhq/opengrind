def min_cost(nums, cost):
    pairs = sorted(zip(nums, cost))
    total = sum(cost)
    running = 0
    target = pairs[0][0]
    for value, weight in pairs:
        running += weight
        if 2 * running >= total:
            target = value
            break
    return sum(weight * abs(value - target) for value, weight in pairs)
