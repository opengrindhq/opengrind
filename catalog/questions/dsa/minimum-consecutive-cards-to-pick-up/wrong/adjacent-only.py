def minimum_card_pickup(cards):
    # Wrong on purpose: only neighbouring cards are compared.
    best = -1
    for j in range(1, len(cards)):
        if cards[j] == cards[j - 1]:
            best = 2
            break
    return best
