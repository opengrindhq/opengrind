def knapsack_max_value(values: list[int], weights: list[int], capacity: int) -> int:
    # Wrong on purpose: take the most valuable items first, whenever they still fit.
    order = sorted(range(len(values)), key=lambda i: values[i], reverse=True)
    room = capacity
    total = 0
    for i in order:
        if weights[i] <= room:
            room -= weights[i]
            total += values[i]
    return total
