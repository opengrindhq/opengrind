def min_transactions(transactions: list[list[int]]) -> int:
    balance = [0] * 12
    for giver, receiver, amount in transactions:
        balance[giver] -= amount
        balance[receiver] += amount
    debts = [b for b in balance if b != 0]
    k = len(debts)
    size = 1 << k
    everyone = size - 1
    # total[mask] is the sum of the balances of the people in mask.
    total = [0] * size
    for mask in range(1, size):
        low = mask & -mask
        total[mask] = total[mask ^ low] + debts[low.bit_length() - 1]
    # best[mask] is the most zero-sum groups that can be picked from the people in mask, nobody used twice.
    best = [0] * size
    for mask in range(1, size):
        for i in range(k):
            if mask >> i & 1:
                smaller = mask ^ (1 << i)
                if best[smaller] > best[mask]:
                    best[mask] = best[smaller]
        if total[mask] == 0:
            best[mask] += 1
    # Every group saves one payment.
    return k - best[everyone]
