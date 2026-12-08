def starting_money(transactions):
    # Wrong on purpose: the largest cost is paid in full on top of every loss, its own loss included.
    total_loss = sum(max(0, cost - cashback) for cost, cashback in transactions)
    return total_loss + max(cost for cost, _ in transactions)
