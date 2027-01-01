def best_hand(ranks, suits):
    if len(set(suits)) == 1:
        return "Flush"
    most = 0
    for rank in ranks:
        count = 0
        for other in ranks:  # read all the cards again, this one included
            if other == rank:
                count += 1
        most = max(most, count)
    if most >= 3:
        return "Three of a Kind"
    if most == 2:
        return "Pair"
    return "High Card"
