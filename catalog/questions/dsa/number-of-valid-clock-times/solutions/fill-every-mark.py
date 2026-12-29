def count_time(time: str) -> int:
    fills = [""]
    for ch in time:
        choices = "0123456789" if ch == "?" else ch
        fills = [fill + choice for fill in fills for choice in choices]

    total = 0
    for fill in fills:
        hour = int(fill[:2])
        minute = int(fill[3:])
        if hour <= 23 and minute <= 59:
            total += 1
    return total
