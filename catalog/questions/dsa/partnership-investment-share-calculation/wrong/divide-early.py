def third_investment(a: int, b: int, total_profit: int, c_share: int) -> int:
    # Wrong on purpose: divides before doubling, so the remainder is lost.
    return (c_share * (a + b) // (total_profit - c_share)) * 2
