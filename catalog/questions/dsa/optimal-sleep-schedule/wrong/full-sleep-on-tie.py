def max_good_wakeups(hours: int, low: int, high: int, sleeps: list[int]) -> int:
    # Wrong on purpose: take the shorter sleep only when it is the one good choice; otherwise take the full sleep.
    w = 0
    count = 0
    for a in sleeps:
        full = (w + a) % hours
        short = (w + a - 1) % hours
        if low <= short <= high and not (low <= full <= high):
            w = short
        else:
            w = full
        if low <= w <= high:
            count += 1
    return count
