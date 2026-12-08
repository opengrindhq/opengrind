def shopping_offers(price, special, needs):
    # Wrong on purpose: every bundle may be bought at most once.
    n = len(price)

    def cheapest(left, unused):
        best = sum(price[i] * left[i] for i in range(n))
        for k in unused:
            offer = special[k]
            if all(left[i] >= offer[i] for i in range(n)):
                rest = tuple(left[i] - offer[i] for i in range(n))
                best = min(best, offer[n] + cheapest(rest, unused - {k}))
        return best

    return cheapest(tuple(needs), frozenset(range(len(special))))
