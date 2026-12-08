def add_days(year: int, month: int, day: int, days: int) -> list[int]:
    def is_leap(y: int) -> bool:
        return y % 4 == 0 and (y % 100 != 0 or y % 400 == 0)

    def year_length(y: int) -> int:
        return 366 if is_leap(y) else 365

    def month_length(y: int, m: int) -> int:
        if m == 2:
            return 29 if is_leap(y) else 28
        return 30 if m in (4, 6, 9, 11) else 31

    # Every 400 years hold the same number of days, so skip those in one step.
    cycles = days // 146097
    year += 400 * cycles
    days -= 146097 * cycles

    # Position of the answer inside its year, counting January 1 as 1.
    pos = day + days
    for m in range(1, month):
        pos += month_length(year, m)

    while pos > year_length(year):
        pos -= year_length(year)
        year += 1

    mon = 1
    while pos > month_length(year, mon):
        pos -= month_length(year, mon)
        mon += 1
    return [year, mon, pos]
