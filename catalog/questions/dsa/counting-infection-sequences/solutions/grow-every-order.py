MOD = 10**9 + 7


def number_of_sequence(n, sick):
    total = n - len(sick)
    orders = [[]]
    for turn in range(1, total + 1):
        longer = []
        for order in orders:
            caught = set(sick + order)
            beside = [p for p in range(n) if p not in caught and (p - 1 in caught or p + 1 in caught)]
            longer += [order + [person] for person in beside]
        orders = longer
    return len(orders) % MOD
