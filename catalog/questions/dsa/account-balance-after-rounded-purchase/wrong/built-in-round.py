def account_balance_after_purchase(purchase_amount: int) -> int:
    # Wrong on purpose: Python's round sends an exact halfway price to the even multiple of 10.
    return 100 - round(purchase_amount / 10) * 10
