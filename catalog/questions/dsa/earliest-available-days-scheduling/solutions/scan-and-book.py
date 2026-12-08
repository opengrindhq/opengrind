def schedule_matches(occupied: list[int], m: int) -> str:
    last = max(occupied)
    blocked = set(occupied)
    if m > last - len(blocked):
        return "No schedule"
    tokens = []
    booked = 0
    for day in range(1, last + 1):
        if day not in blocked and booked < m:
            tokens.append("X")
            booked += 1
        else:
            tokens.append(str(day))
    return " ".join(tokens)
