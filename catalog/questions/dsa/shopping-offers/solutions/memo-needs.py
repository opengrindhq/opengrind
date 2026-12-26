def shopping_offers(price, special, needs):
    n = len(price)
    cache = {}

    def cheapest(left):
        # Least total for exactly the pieces in `left`, a tuple so it can be a dictionary key.
        if left in cache:
            return cache[left]
        singly = sum(price[i] * left[i] for i in range(n))
        best = singly
        for offer in special:
            if all(left[i] >= offer[i] for i in range(n)):
                rest = tuple(left[i] - offer[i] for i in range(n))
                after = cheapest(rest)  # what the pieces still needed cost
                total = offer[n] + after
                best = min(best, total)
        cache[left] = best
        return best

    result = cheapest(tuple(needs))
    return result
