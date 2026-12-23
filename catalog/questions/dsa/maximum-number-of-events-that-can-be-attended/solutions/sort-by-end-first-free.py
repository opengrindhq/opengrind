def max_events(events: list[list[int]]) -> int:
    next_free = {}  # a day that is taken points to the day to try next

    def first_free(day: int) -> int:
        root = day
        while root in next_free:
            root = next_free[root]
        while day != root:
            up = next_free[day]
            next_free[day] = root
            day = up
        return root

    by_end = sorted(events, key=lambda event: event[1])
    attended = 0
    for start, end in by_end:
        day = first_free(start)
        if day <= end:
            next_free[day] = day + 1
            attended += 1
    return attended
