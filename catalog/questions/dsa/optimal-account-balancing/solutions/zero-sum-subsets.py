def min_transactions(transactions: list[list[int]]) -> int:
    balance = [0] * 12
    for giver, receiver, amount in transactions:
        balance[giver] -= amount
        balance[receiver] += amount
    debts = [b for b in balance if b != 0]
    k = len(debts)
    size = 1 << k
    # total[mask] is the sum of the balances in the subset mask.
    total = [0] * size
    for mask in range(1, size):
        low = mask & -mask
        total[mask] = total[mask ^ low] + debts[low.bit_length() - 1]
    # best[mask] is the most zero-sum groups the people in mask can be split into.
    best = [0] * size
    for mask in range(1, size):
        for i in range(k):
            if mask >> i & 1:
                best[mask] = max(best[mask], best[mask ^ (1 << i)])
        if total[mask] == 0:
            best[mask] += 1
    # Each group of size m needs m minus 1 payments.
    return k - best[size - 1]
