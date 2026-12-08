def max_profit(slots, payments, requests):
    # Wrong on purpose: each company takes the first free slot on its list, and nobody is ever moved.
    taken = [False] * slots
    total = 0
    for company in sorted(range(len(payments)), key=lambda c: -payments[c]):
        for slot in requests[company]:
            if not taken[slot]:
                taken[slot] = True
                total += payments[company]
                break
    return total
