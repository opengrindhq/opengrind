def min_cash_flow(money: list[list[int]]) -> int:
    n = len(money)
    balance = [0] * n
    for i in range(n):
        for j in range(n):
            # Person i owes person j: out of one balance, into the other.
            balance[i] -= money[i][j]
            balance[j] += money[i][j]
    total = 0
    for person in range(n):
        if balance[person] > 0:
            total += balance[person]
    return total
