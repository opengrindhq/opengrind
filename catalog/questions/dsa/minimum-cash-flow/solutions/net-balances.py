def min_cash_flow(money: list[list[int]]) -> int:
    n = len(money)
    balance = [0] * n
    for i in range(n):
        for j in range(n):
            balance[i] -= money[i][j]
            balance[j] += money[i][j]
    return sum(b for b in balance if b > 0)
