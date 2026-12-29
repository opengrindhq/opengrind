from bisect import bisect_right


def assign_tickets(prices: list[int], budgets: list[int]) -> list[int]:
    order = sorted(prices)
    n = len(order)
    # Slot k stands for order[k - 1]; slot 0 means no unsold ticket is left.
    # An unsold slot points to itself, a sold one to a slot before it.
    parent = list(range(n + 1))

    result = []
    for budget in budgets:
        reach = bisect_right(order, budget)  # the last slot within budget
        slot = reach
        while parent[slot] != slot:
            at = slot
            link = parent[at]
            parent[at] = parent[link]  # skip a slot, so the next walk is shorter
            slot = parent[at]
        paid = -1
        if slot > 0:
            paid = order[slot - 1]
            parent[slot] = slot - 1
        result.append(paid)
    return result
