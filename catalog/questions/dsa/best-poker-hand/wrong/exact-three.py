def best_hand(ranks, suits):
    if len(set(suits)) == 1:
        return "Flush"
    counts = {}
    for rank in ranks:
        counts[rank] = counts.get(rank, 0) + 1
    most = max(counts.values())
    if most == 3:
        return "Three of a Kind"
    if most == 2:
        return "Pair"
    return "High Card"
