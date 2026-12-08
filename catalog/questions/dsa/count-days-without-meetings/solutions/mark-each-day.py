def count_days(days: int, meetings: list[list[int]]) -> int:
    busy = set()
    for start, end in meetings:
        for day in range(start, end + 1):
            busy.add(day)
    return days - len(busy)
