def schedule_matches(occupied: list[int], m: int) -> str:
    last = max(occupied)
    tokens = []
    booked = 0
    for day in range(1, last + 1):
        blocked = False
        for i in range(len(occupied)):
            if occupied[i] == day:
                blocked = True
                break
        if not blocked and booked < m:
            tokens.append("X")
            booked += 1
        else:
            tokens.append(str(day))
    if booked < m:
        return "No schedule"
    return " ".join(tokens)
