def is_leap(year: int) -> bool:
    return year % 4 == 0 and (year % 100 != 0 or year % 400 == 0)


def days_in_month(year: int, month: int) -> int:
    if month == 2:
        return 29 if is_leap(year) else 28
    return 30 if month in (4, 6, 9, 11) else 31


def days_between_dates(date1: str, date2: str) -> int:
    # Zero-padded dates in this form sort in calendar order.
    start, end = sorted([date1, date2])
    year, month, day = (int(part) for part in start.split("-"))
    today = start
    steps = 0
    while today != end:
        day += 1
        if day > days_in_month(year, month):
            day = 1
            month += 1
            if month > 12:
                month = 1
                year += 1
        today = "%04d-%02d-%02d" % (year, month, day)
        steps += 1
    return steps
