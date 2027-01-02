def max_items_under_budget(costs: list[int], types: list[int], budget: int, fee: int) -> int:
    def count_within(ordered: list[int], limit: int) -> int:
        total = 0
        count = 0
        for cost in ordered:
            after = total + cost
            if after > limit:
                break  # every later item costs at least as much
            total = after
            count += 1
        return count

    zeros = sorted(c for c, t in zip(costs, types) if t == 0)
    items = sorted(costs)
    room = budget - fee

    # No type-1 item: only the type-0 items are in play, with the whole budget.
    without = count_within(zeros, budget)
    # The fee is paid: any mix of items may be used, with what the fee leaves.
    paying = count_within(items, room) if room >= 0 else 0
    return max(without, paying)
