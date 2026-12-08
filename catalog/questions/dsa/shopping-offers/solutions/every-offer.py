def shopping_offers(price, special, needs):
    n = len(price)

    def cheapest(left):
        best = sum(price[i] * left[i] for i in range(n))
        for offer in special:
            if all(left[i] >= offer[i] for i in range(n)):
                best = min(best, offer[n] + cheapest([left[i] - offer[i] for i in range(n)]))
        return best

    return cheapest(list(needs))
