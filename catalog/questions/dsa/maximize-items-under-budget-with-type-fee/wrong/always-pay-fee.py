def max_items_under_budget(costs, types, budget, fee):
    # Wrong on purpose: always pays the fee, even when no type-1 item is picked.
    room = budget - fee
    if room < 0:
        return 0
    total = 0
    count = 0
    for cost in sorted(costs):
        if total + cost > room:
            break
        total += cost
        count += 1
    return count
