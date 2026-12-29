from bisect import bisect_right


def assign_tickets(prices: list[int], budgets: list[int]) -> list[int]:
    # Wrong on purpose: it follows one link and never asks whether that slot is sold too.
    order = sorted(prices)
    parent = list(range(len(order) + 1))
    result = []
    for budget in budgets:
        slot = parent[bisect_right(order, budget)]
        if slot == 0:
            result.append(-1)
        else:
            result.append(order[slot - 1])
            parent[slot] = slot - 1
    return result
