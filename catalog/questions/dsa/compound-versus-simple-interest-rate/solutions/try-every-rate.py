def find_rate(principal: int, difference: int) -> int:
    for rate in range(1, 101):
        # Simple interest charges this much in both years.
        first_year = principal * rate / 100
        # Compound interest charges its second year on the larger amount.
        second_year = (principal + first_year) * rate / 100
        extra = second_year - first_year
        # The extra has at most 4 decimals, so a real miss is at least 0.0001.
        if abs(extra - difference) < 0.00005:
            return rate
    return -1
