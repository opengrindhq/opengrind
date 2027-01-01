def calculate_tax(brackets: list[list[int]], income: int) -> float:
    tax = 0.0
    edge = 0  # where the bracket before this one ended
    for i in range(len(brackets)):
        if edge >= income:
            break
        upper, percent = brackets[i]
        taxed = min(income, upper) - edge  # the dollars that fall inside this bracket
        owed = taxed * percent / 100
        tax += owed
        edge = upper
    return tax
