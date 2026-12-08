def calculate_tax(brackets: list[list[int]], income: int) -> float:
    # Wrong on purpose: only brackets the income passes completely are taxed.
    tax = 0.0
    edge = 0
    for upper, percent in brackets:
        if upper > income:
            break
        tax += (upper - edge) * percent / 100
        edge = upper
    return tax
