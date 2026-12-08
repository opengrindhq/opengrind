def day_of_the_week(day: int, month: int, year: int) -> str:
    # Wrong on purpose: treats every year divisible by four as a leap year, so 2100 gets a February 29.
    names = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"]
    days = 0
    for y in range(1971, year):
        days += 366 if y % 4 == 0 else 365
    month_days = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31]
    for m in range(1, month):
        days += month_days[m - 1]
        if m == 2 and year % 4 == 0:
            days += 1
    days += day - 1
    return names[(5 + days) % 7]
