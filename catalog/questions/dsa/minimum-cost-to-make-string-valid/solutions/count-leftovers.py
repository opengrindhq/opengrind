def min_cost_to_make_valid(s: str) -> int:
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
    closer_flips = (closers + 1) // 2
    opener_flips = (openers + 1) // 2
    return closer_flips + opener_flips
