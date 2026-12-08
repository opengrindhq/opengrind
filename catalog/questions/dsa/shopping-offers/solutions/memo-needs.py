def shopping_offers(price, special, needs):
    n = len(price)
    cache = {}

    def cheapest(left):
        if left in cache:
            return cache[left]
        best = sum(price[i] * left[i] for i in range(n))
        for offer in special:
            if all(left[i] >= offer[i] for i in range(n)):
                rest = tuple(left[i] - offer[i] for i in range(n))
                best = min(best, offer[n] + cheapest(rest))
        cache[left] = best
        return best

    return cheapest(tuple(needs))
