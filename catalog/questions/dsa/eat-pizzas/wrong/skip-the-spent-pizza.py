def max_weight(pizzas: list[int]) -> int:
    # Wrong on purpose: the even days gain the next pizzas down, with no heavier pizza spent above them.
    ranked = sorted(pizzas, reverse=True)
    days = len(ranked) // 4
    odd_days = (days + 1) // 2
    even_days = days // 2
    return sum(ranked[:odd_days]) + sum(ranked[odd_days: odd_days + even_days])
