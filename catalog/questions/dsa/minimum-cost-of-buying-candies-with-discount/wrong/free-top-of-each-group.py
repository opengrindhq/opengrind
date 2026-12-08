def minimum_cost(cost: list[int]) -> int:
    # Wrong on purpose: the most expensive candy of each group of three is made free.
    ordered = sorted(cost, reverse=True)
    total = 0
    for i, price in enumerate(ordered):
        if i % 3 != 0:
            total += price
    return total
