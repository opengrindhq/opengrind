def max_profit(slots: int, payments: list[int], requests: list[list[int]]) -> int:
    owner = [-1] * slots  # the company holding each slot, or -1 when it is free

    def place(company, tried):
        for slot in requests[company]:
            if tried[slot]:
                continue
            tried[slot] = True
            if owner[slot] == -1 or place(owner[slot], tried):
                owner[slot] = company
                return True
        return False

    total = 0
    for company in sorted(range(len(payments)), key=lambda c: -payments[c]):
        if place(company, [False] * slots):
            total += payments[company]
    return total
