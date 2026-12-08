def knapsack_max_value(values: list[int], weights: list[int], capacity: int) -> int:
    # Wrong on purpose: take items by value per unit of weight, best first, whenever they still fit.
    order = sorted(range(len(values)), key=lambda i: values[i] / weights[i], reverse=True)
    room = capacity
    total = 0
    for i in order:
        if weights[i] <= room:
            room -= weights[i]
            total += values[i]
    return total
