def min_transactions(transactions: list[list[int]]) -> int:
    # Wrong on purpose: pairs owed and owing amounts in the order people appear, without regrouping them.
    balance = [0] * 12
    for giver, receiver, amount in transactions:
        balance[giver] -= amount
        balance[receiver] += amount
    owed = [b for b in balance if b > 0]
    owing = [-b for b in balance if b < 0]
    i = j = count = 0
    while i < len(owed) and j < len(owing):
        paid = min(owed[i], owing[j])
        owed[i] -= paid
        owing[j] -= paid
        count += 1
        if owed[i] == 0:
            i += 1
        if owing[j] == 0:
            j += 1
    return count
