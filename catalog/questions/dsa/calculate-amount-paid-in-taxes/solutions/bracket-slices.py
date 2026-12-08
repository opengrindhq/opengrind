def calculate_tax(brackets: list[list[int]], income: int) -> float:
    tax = 0.0
    edge = 0
    for upper, percent in brackets:
        if edge >= income:
            break
        # Only the dollars between the previous edge and the income, capped at this bracket's upper edge.
        taxed = min(income, upper) - edge
        tax += taxed * percent / 100
        edge = upper
    return tax
