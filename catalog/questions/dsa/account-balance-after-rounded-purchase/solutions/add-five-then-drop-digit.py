def account_balance_after_purchase(purchase_amount: int) -> int:
    # Adding 5 before dropping the last digit sends a price ending in 5 up to the next multiple of 10.
    rounded = (purchase_amount + 5) // 10 * 10
    return 100 - rounded
