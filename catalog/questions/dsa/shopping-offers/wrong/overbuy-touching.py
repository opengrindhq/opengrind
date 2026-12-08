def shopping_offers(price, special, needs):
    # Wrong on purpose: a bundle is allowed when it covers any piece still needed, and the extra pieces are dropped.
    n = len(price)

    def cheapest(left):
        best = sum(price[i] * left[i] for i in range(n))
        for offer in special:
            if any(left[i] > 0 and offer[i] > 0 for i in range(n)):
                rest = tuple(max(0, left[i] - offer[i]) for i in range(n))
                best = min(best, offer[n] + cheapest(rest))
        return best

    return cheapest(tuple(needs))
