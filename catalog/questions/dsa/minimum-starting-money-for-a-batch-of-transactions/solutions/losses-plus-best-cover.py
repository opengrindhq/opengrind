def starting_money(transactions):
    total_loss = 0
    best_cover = 0
    for cost, cashback in transactions:
        total_loss += max(0, cost - cashback)
        best_cover = max(best_cover, min(cost, cashback))
    return total_loss + best_cover
