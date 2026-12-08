def assign_tickets(prices: list[int], budgets: list[int]) -> list[int]:
    remaining = list(prices)
    result = []
    for budget in budgets:
        best = -1
        best_index = -1
        for i, price in enumerate(remaining):
            if price <= budget and price > best:
                best = price
                best_index = i
        if best_index == -1:
            result.append(-1)
        else:
            result.append(best)
            remaining.pop(best_index)
    return result
