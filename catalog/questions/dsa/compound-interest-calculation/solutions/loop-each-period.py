def final_amount(principal: float, rate: float, periods: int) -> float:
    amount = principal
    for period in range(1, periods + 1):
        interest = amount * rate / 100
        amount += interest
    return amount
