def min_transactions(transactions: list[list[int]]) -> int:
    # Wrong on purpose: pairs the people who owe with the people who are owed in number order, without looking for groups.
    balance = [0] * 12
    for giver, receiver, amount in transactions:
        balance[giver] -= amount
        balance[receiver] += amount
    payers = [p for p in range(12) if balance[p] > 0]
    takers = [p for p in range(12) if balance[p] < 0]
    owes = [balance[p] for p in payers]
    owed = [-balance[p] for p in takers]
    i = j = count = 0
    while i < len(owes) and j < len(owed):
        payer, taker = payers[i], takers[j]
        paid = min(owes[i], owed[j])
        owes[i] -= paid
        owed[j] -= paid
        still_owes, still_owed = owes[i], owed[j]
        count += 1
        if still_owes == 0:
            i += 1
        if still_owed == 0:
            j += 1
    return count
