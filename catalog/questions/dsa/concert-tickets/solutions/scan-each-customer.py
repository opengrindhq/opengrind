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
        result.append(best)  # still -1 when no unsold ticket fits
        if best_index != -1:
            remaining.pop(best_index)
    return result
