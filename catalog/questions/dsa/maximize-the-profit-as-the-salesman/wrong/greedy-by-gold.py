def maximize_the_profit(n, offers):
    # Wrong on purpose: takes the biggest price first, so one large offer can block two smaller ones.
    used = [False] * n
    total = 0
    for start, end, gold in sorted(offers, key=lambda o: -o[2]):
        if not any(used[start:end + 1]):
            for house in range(start, end + 1):
                used[house] = True
            total += gold
    return total
