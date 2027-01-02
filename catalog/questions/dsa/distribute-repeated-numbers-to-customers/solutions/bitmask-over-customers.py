from collections import Counter


def can_distribute(nums, quantity):
    stock = list(Counter(nums).values())
    m = len(quantity)
    full = 1 << m
    # Total quantity wanted by each group of customers (one bit per customer).
    need = [0] * full
    for mask in range(1, full):
        low = mask & -mask
        need[mask] = need[mask ^ low] + quantity[low.bit_length() - 1]
    # served[mask]: every customer in mask can be served by the values seen so far.
    served = [False] * full
    served[0] = True
    for have in stock:
        grown = served[:]
        for mask in range(1, full):
            if grown[mask]:
                continue
            # This value serves one group inside mask; the rest must already be served.
            sub = mask
            while sub:
                rest = mask ^ sub
                if need[sub] <= have and served[rest]:
                    grown[mask] = True
                    break
                sub = (sub - 1) & mask
        served = grown
    return served[full - 1]
