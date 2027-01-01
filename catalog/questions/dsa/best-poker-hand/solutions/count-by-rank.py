def best_hand(ranks, suits):
    distinct_suits = set()
    for suit in suits:
        distinct_suits.add(suit)
    if len(distinct_suits) == 1:
        return "Flush"
    counts = {}
    most = 0
    for rank in ranks:
        count = counts.get(rank, 0) + 1
        counts[rank] = count
        most = max(most, count)  # the biggest group of one rank so far
    if most >= 3:
        return "Three of a Kind"
    if most == 2:
        return "Pair"
    return "High Card"
