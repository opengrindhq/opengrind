def day_of_the_week(day: int, month: int, year: int) -> str:
    names = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"]

    def is_leap(y: int) -> bool:
        return y % 4 == 0 and (y % 100 != 0 or y % 400 == 0)

    days = 0
    for y in range(1971, year):
        days += 366 if is_leap(y) else 365

    month_days = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31]
    for m in range(1, month):
        days += month_days[m - 1]
        if m == 2 and is_leap(year):
            days += 1
    days += day - 1

    # 1 January 1971 was a Friday, which is index 5 in names.
    return names[(5 + days) % 7]
