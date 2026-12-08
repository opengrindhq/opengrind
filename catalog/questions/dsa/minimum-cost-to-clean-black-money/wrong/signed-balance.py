def min_cost(houses: list[int]) -> int:
    # Wrong on purpose: the running balance is added without taking its absolute value.
    total = 0
    balance = 0
    for h in houses:
        balance += h
        total += balance
    return total
