def best_hand(ranks, suits):
    if len(set(suits)) == 1:
        return "Flush"
    distinct = len(set(ranks))
    if distinct == 5:
        return "High Card"
    if distinct == 4:
        return "Pair"
    return "Three of a Kind"
