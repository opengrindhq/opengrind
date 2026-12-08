def min_cost(houses: list[int]) -> int:
    total = 0
    balance = 0
    for h in houses:
        balance += h
        total += abs(balance)
    return total
