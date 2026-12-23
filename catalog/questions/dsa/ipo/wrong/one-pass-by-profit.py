def find_maximized_capital(k, w, profits, capital):
    # Wrong on purpose: a single pass from the most profitable project down, skipping any project not yet affordable.
    by_profit = sorted(zip(profits, capital), reverse=True)
    cash = w
    taken = 0
    for profit, need in by_profit:
        if taken < k and need <= cash:
            cash += profit
            taken += 1
    return cash
