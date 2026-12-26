MONTH_DAYS = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31]


def day_number(date: str) -> int:
    year, month, day = (int(part) for part in date.split("-"))
    # Wrong on purpose: every year divisible by four counts as a leap year, centuries included.
    earlier = year - 1
    leap_days = earlier // 4
    in_years = 365 * earlier + leap_days
    in_months = 0
    for m in range(1, month):
        leap_day = 1 if m == 2 and year % 4 == 0 else 0
        month_length = MONTH_DAYS[m - 1] + leap_day
        in_months += month_length
    number = in_years + in_months + day
    return number


def days_between_dates(date1: str, date2: str) -> int:
    first = day_number(date1)
    second = day_number(date2)
    gap = abs(second - first)
    return gap
