def final_amount(principal: float, rate: float, periods: int) -> float:
    return principal * (1 + rate / 100) ** periods
