def day_of_the_week(day: int, month: int, year: int) -> str:
    # Wrong on purpose: treats every year divisible by four as a leap year, so 2100 gets a February 29.
    names = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"]
    in_years = 0
    for y in range(1971, year):
        in_years += 366 if y % 4 == 0 else 365
    month_days = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31]
    in_months = 0
    next_first = names[(5 + in_years) % 7]
    for m in range(1, month):
        month_length = month_days[m - 1]
        if m == 2 and year % 4 == 0:
            month_length += 1
        in_months += month_length
        next_first = names[(5 + in_years + in_months) % 7]
    rest = day - 1
    total = in_years + in_months + rest
    return names[(5 + total) % 7]
