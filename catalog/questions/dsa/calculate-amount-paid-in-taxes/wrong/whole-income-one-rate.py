def calculate_tax(brackets: list[list[int]], income: int) -> float:
    # Wrong on purpose: the whole income is taxed at the rate of the bracket it ends in.
    for upper, percent in brackets:
        if income <= upper:
            return income * percent / 100
    return 0.0
