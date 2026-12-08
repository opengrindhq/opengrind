def min_cash_flow(money: list[list[int]]) -> int:
    # Wrong on purpose: add up every debt as if none of them cancel.
    return sum(sum(row) for row in money)
