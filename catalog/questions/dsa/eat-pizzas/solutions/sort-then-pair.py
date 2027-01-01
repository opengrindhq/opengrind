def max_weight(pizzas: list[int]) -> int:
    ranked = sorted(pizzas, reverse=True)
    days = len(ranked) // 4
    odd_days = (days + 1) // 2
    top = 0  # the heaviest pizza not yet used
    total = 0
    # Plan all the odd days, then all the even days.
    for day in range(days):
        if day >= odd_days:
            top += 1  # an even day spends one pizza above its gain
        gain = ranked[top]
        top += 1
        total += gain
    return total
