def max_profit(present: list[int], future: list[int], budget: int) -> int:
    # Wrong on purpose: buy by profit per unit of cost, skipping what no longer fits.
    order = sorted(range(len(present)), key=lambda i: (future[i] - present[i]) / present[i], reverse=True)
    total = 0
    spent = 0
    for i in order:
        profit = future[i] - present[i]
        if profit <= 0:
            break
        if spent + present[i] <= budget:
            spent += present[i]
            total += profit
    return total
