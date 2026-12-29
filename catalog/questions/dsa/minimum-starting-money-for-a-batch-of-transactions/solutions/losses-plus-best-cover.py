def starting_money(transactions):
    total_loss = 0
    best_cover = 0
    for cost, cashback in transactions:
        loss = max(0, cost - cashback)  # gone for good
        cover = min(cost, cashback)  # needed on hand, then paid back
        total_loss += loss
        best_cover = max(best_cover, cover)
    return total_loss + best_cover
