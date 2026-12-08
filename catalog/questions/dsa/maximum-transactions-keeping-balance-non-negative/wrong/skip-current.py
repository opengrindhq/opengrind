def max_transactions(amounts: list[int]) -> int:
    # Wrong on purpose: skip any transaction that would take the balance below zero.
    balance = 0
    kept = 0
    for amount in amounts:
        if balance + amount >= 0:
            balance += amount
            kept += 1
    return kept
