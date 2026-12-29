def min_cost(houses: list[int]) -> int:
    total = 0
    balance = 0
    for h in houses:
        balance += h
        crossing = abs(balance)
        total += crossing
    return total
