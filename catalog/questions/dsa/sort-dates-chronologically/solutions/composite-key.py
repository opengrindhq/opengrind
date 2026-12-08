def sort_dates(dates: list[list[int]]) -> list[list[int]]:
    return sorted(dates, key=lambda d: (d[2], d[1], d[0]))
