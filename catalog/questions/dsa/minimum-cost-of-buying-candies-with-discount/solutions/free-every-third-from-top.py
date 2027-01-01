def minimum_cost(cost: list[int]) -> int:
    ordered = sorted(cost, reverse=True)
    total = 0
    for i, price in enumerate(ordered):
        spot = i % 3  # its place in the deal: 0 and 1 are paid for, 2 is free
        if spot != 2:
            total += price
    return total
