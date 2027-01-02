def max_weight(pizzas: list[int]) -> int:
    # Wrong on purpose: the days take the heavy pizzas in calendar order, so an early even day spends one an odd day could gain.
    ranked = sorted(pizzas, reverse=True)
    days = len(ranked) // 4
    top = 0
    total = 0
    for day in range(days):
        if day % 2 == 1:
            top += 1
        gain = ranked[top]
        top += 1
        total += gain
    return total
