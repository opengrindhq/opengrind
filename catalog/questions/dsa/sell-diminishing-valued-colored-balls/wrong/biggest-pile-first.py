def max_profit(inventory, orders):
    # Wrong on purpose: empties the biggest colour first, then moves on to the next biggest.
    piles = sorted(inventory, reverse=True)
    total = 0
    left = orders
    for pile in piles:
        take = min(left, pile)
        total += sum(pile - j for j in range(take))
        left -= take
        if left == 0:
            break
    return total % (10 ** 9 + 7)
