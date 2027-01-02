def max_items_under_budget(costs, types, budget, fee):
    # Wrong on purpose: one walk from the lowest cost up, paying the fee as soon as a type-1 item comes first.
    items = sorted(zip(costs, types))
    left = budget
    paid = False
    count = 0
    for cost, kind in items:
        due = cost
        if kind == 1 and not paid:
            due += fee
        if due > left:
            break
        left -= due
        count += 1
        if kind == 1:
            paid = True
    return count
