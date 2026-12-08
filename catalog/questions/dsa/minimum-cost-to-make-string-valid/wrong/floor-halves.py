def min_cost_to_make_valid(s: str) -> int:
    # Wrong on purpose: halves each leftover run rounding down.
    if len(s) % 2 == 1:
        return -1
    openers = 0
    closers = 0
    for c in s:
        if c == '{':
            openers += 1
        elif openers > 0:
            openers -= 1
        else:
            closers += 1
    return openers // 2 + closers // 2
