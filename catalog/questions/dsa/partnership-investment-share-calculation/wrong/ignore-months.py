def third_investment(a: int, b: int, total_profit: int, c_share: int) -> int:
    # Wrong on purpose: treats the late joiner as if they were in for the full year.
    return c_share * (a + b) // (total_profit - c_share)
