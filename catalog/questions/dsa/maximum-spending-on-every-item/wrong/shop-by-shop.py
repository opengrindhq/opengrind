def max_spending(values: list[list[int]]) -> int:
    # Wrong on purpose: finishes one shop before starting the next.
    bought = []
    total = 0
    for row in values:
        for value in reversed(row):
            bought.append(value)
            paid = value * len(bought)  # the day is how many are bought so far
            total += paid
    return total
