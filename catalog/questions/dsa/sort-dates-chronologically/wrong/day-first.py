def sort_dates(dates: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: the day is compared before the month and the year.
    return sorted(dates, key=lambda d: (d[0], d[1], d[2]))
