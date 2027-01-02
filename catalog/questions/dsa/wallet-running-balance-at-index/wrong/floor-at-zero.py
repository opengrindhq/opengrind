def running_balance(transactions: list[int], index: int) -> int:
    # Wrong on purpose: a balance below zero is set to zero, so money that was taken out is forgotten.
    balance = 0
    for i in range(index + 1):
        balance = max(0, balance + transactions[i])
    return balance
