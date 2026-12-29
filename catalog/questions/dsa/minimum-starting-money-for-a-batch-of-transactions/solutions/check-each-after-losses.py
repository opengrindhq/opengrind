def starting_money(transactions):
    n = len(transactions)
    losses = [max(0, cost - cashback) for cost, cashback in transactions]
    most = 0
    for i in range(n):
        lost_before = 0  # every other loss, all of them before transaction i
        for j in range(n):
            if j != i:
                lost_before += losses[j]
        cost = transactions[i][0]
        need = lost_before + cost
        most = max(most, need)
    return most
