def shopping_offers(price, special, needs):
    # Wrong on purpose: always takes the bundle that saves the most money right now.
    n = len(price)
    left = list(needs)
    total = 0
    while True:
        savings = []
        for offer in special:
            if all(left[i] >= offer[i] for i in range(n)):
                saving = sum(price[i] * offer[i] for i in range(n)) - offer[n]
                if saving > 0:
                    savings.append((saving, offer))
        if not savings:
            break
        _, best = max(savings, key=lambda s: s[0])
        total += best[n]
        for i in range(n):
            left[i] -= best[i]
    return total + sum(price[i] * left[i] for i in range(n))
