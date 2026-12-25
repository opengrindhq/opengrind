def min_cash_flow(money: list[list[int]]) -> int:
    # Wrong on purpose: cancel the debts between each pair, then add up what is left.
    n = len(money)
    total = 0
    for i in range(n - 1):
        for j in range(i + 1, n):
            total += abs(money[i][j] - money[j][i])
    return total
