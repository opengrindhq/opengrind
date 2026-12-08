def minimum_cost(cost: list[int]) -> int:
    ordered = sorted(cost, reverse=True)
    total = 0
    for i, price in enumerate(ordered):
        if i % 3 != 2:
            total += price
    return total
