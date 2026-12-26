def day_of_the_week(day: int, month: int, year: int) -> str:
    names = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"]

    def is_leap(y: int) -> bool:
        return y % 4 == 0 and (y % 100 != 0 or y % 400 == 0)

    # 1 January 1971 was a Friday, which is index 5 in names.
    # new_year and next_first only follow the count along: the answer needs just the total.
    in_years = 0
    new_year = names[(5 + in_years) % 7]
    for y in range(1971, year):
        year_length = 366 if is_leap(y) else 365
        in_years += year_length
        new_year = names[(5 + in_years) % 7]  # 1 January of the next year

    month_days = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31]
    in_months = 0
    next_first = new_year
    for m in range(1, month):
        month_length = month_days[m - 1]
        if m == 2 and is_leap(year):
            month_length += 1
        in_months += month_length
        next_first = names[(5 + in_years + in_months) % 7]  # the 1st of the next month

    rest = day - 1
    total = in_years + in_months + rest
    return names[(5 + total) % 7]
