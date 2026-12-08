from bisect import bisect_right


def assign_tickets(prices: list[int], budgets: list[int]) -> list[int]:
    # Wrong on purpose: the ticket is priced but never taken off sale.
    order = sorted(prices)
    result = []
    for budget in budgets:
        k = bisect_right(order, budget)
        result.append(order[k - 1] if k > 0 else -1)
    return result
