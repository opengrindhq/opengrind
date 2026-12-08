def max_weight(pizzas: list[int]) -> int:
    ranked = sorted(pizzas, reverse=True)
    days = len(ranked) // 4
    odd_days = (days + 1) // 2
    even_days = days // 2
    # After the odd days' gains, each even day spends one heavier pizza and gains the next one down.
    return sum(ranked[:odd_days]) + sum(ranked[odd_days + 1: odd_days + 2 * even_days: 2])
