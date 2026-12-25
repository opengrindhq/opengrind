def count_days(days: int, meetings: list[list[int]]) -> int:
    covered = set()
    for start, end in meetings:
        for day in range(start, end + 1):
            covered.add(day)
    return days - len(covered)
