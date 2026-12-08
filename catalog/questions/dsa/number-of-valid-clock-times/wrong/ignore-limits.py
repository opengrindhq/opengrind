def count_time(time: str) -> int:
    # Wrong on purpose: treats every ? as a free digit, so the hour and minute limits are never applied.
    total = 1
    for ch in time:
        if ch == "?":
            total *= 10
    return total
