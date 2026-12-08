def final_amount(principal: float, rate: float, periods: int) -> float:
    amount = principal
    for _ in range(periods):
        amount *= 1 + rate / 100
    return amount
