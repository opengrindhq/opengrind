def calculate_tax(brackets: list[list[int]], income: int) -> float:
    # Wrong on purpose: every bracket taxes the money from zero, not from the edge before it.
    tax = 0.0
    edge = 0
    for upper, percent in brackets:
        if edge >= income:
            break
        tax += min(income, upper) * percent / 100
        edge = upper
    return tax
