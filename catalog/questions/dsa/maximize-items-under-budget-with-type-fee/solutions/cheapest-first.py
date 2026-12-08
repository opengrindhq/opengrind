def max_items_under_budget(costs: list[int], types: list[int], budget: int, fee: int) -> int:
    def count_within(sorted_costs: list[int], limit: int) -> int:
        total = 0
        count = 0
        for cost in sorted_costs:
            if total + cost > limit:
                break
            total += cost
            count += 1
        return count

    # Without a type-1 item, only the type-0 items are in play and no fee is paid.
    best = count_within(sorted(c for c, t in zip(costs, types) if t == 0), budget)
    # With a type-1 item, the fee comes out of the budget, and any mix of items may be used.
    room = budget - fee
    if room >= 0:
        best = max(best, count_within(sorted(costs), room))
    return best
