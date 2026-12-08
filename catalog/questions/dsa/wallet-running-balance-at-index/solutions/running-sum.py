def running_balance(transactions: list[int], index: int) -> int:
    balance = 0
    for i in range(index + 1):
        balance += transactions[i]
    return balance
