def third_investment(a: int, b: int, total_profit: int, c_share: int) -> int:
    # The late joiner's share is c_share of total_profit, and their weight is x out of 2a + 2b + x.
    return 2 * c_share * (a + b) // (total_profit - c_share)
