def max_spending(values: list[list[int]]) -> int:
    ordered = sorted(value for row in values for value in row)
    total = 0
    for day, value in enumerate(ordered, 1):  # smallest value on day 1
        paid = value * day
        total += paid
    return total
