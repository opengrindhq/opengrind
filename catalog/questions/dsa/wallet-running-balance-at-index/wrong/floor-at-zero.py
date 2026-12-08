def running_balance(transactions: list[int], index: int) -> int:
    # Wrong on purpose: the balance is treated as never going below zero, so overdrafts are forgotten.
    balance = 0
    for i in range(index + 1):
        balance = max(0, balance + transactions[i])
    return balance
