def shopping_offers(price, special, needs):
    n = len(price)

    def cheapest(left):
        # Least total for exactly the pieces in `left`.
        singly = sum(price[i] * left[i] for i in range(n))
        best = singly
        for offer in special:
            if all(left[i] >= offer[i] for i in range(n)):
                rest = [left[i] - offer[i] for i in range(n)]
                after = cheapest(rest)  # what the pieces still needed cost
                total = offer[n] + after
                best = min(best, total)
        return best

    result = cheapest(list(needs))
    return result
