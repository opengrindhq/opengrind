def running_balance(transactions: list[int], index: int) -> int:
    # Wrong on purpose: index 0 is treated as having no balance yet, so the first transaction is dropped.
    if index == 0:
        return 0
    balance = 0
    for i in range(index + 1):
        balance += transactions[i]
    return balance
