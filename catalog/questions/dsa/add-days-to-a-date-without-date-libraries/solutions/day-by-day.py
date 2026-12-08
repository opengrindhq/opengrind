def add_days(year: int, month: int, day: int, days: int) -> list[int]:
    def month_length(y: int, m: int) -> int:
        if m == 2:
            leap = y % 4 == 0 and (y % 100 != 0 or y % 400 == 0)
            return 29 if leap else 28
        return 30 if m in (4, 6, 9, 11) else 31

    for _ in range(days):
        day += 1
        if day > month_length(year, month):
            day = 1
            month += 1
            if month > 12:
                month = 1
                year += 1
    return [year, month, day]
