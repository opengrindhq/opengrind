def max_items_under_budget(costs: list[int], types: list[int], budget: int, fee: int) -> int:
    # Try every set of items, and keep the largest count among the sets the budget covers.
    n = len(costs)
    best = 0
    for mask in range(1 << n):
        # Bit i of mask says whether item i is taken.
        taken = []
        total = 0
        charge = 0
        for i in range(n):
            if mask >> i & 1:
                taken.append(costs[i])
                total += costs[i]
                if types[i] == 1:
                    charge = fee  # paid once, however many type-1 items are taken
        paid = total + charge
        if paid <= budget and len(taken) > best:
            best = len(taken)
    return best
