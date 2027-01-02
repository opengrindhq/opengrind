def schedule_matches(occupied: list[int], m: int) -> str:
    last = max(occupied)
    blocked = set()
    free = last
    for listed in occupied:
        if listed not in blocked:
            blocked.add(listed)
            free -= 1
    if m > free:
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
