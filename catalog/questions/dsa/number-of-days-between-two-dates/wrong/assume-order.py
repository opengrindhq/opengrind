MONTH_DAYS = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31]


def is_leap(year: int) -> bool:
    return year % 4 == 0 and (year % 100 != 0 or year % 400 == 0)


def day_number(date: str) -> int:
    year, month, day = (int(part) for part in date.split("-"))
    earlier = year - 1
    leap_days = earlier // 4 - earlier // 100 + earlier // 400
    in_years = 365 * earlier + leap_days
    in_months = 0
    for m in range(1, month):
        leap_day = 1 if m == 2 and is_leap(year) else 0
        month_length = MONTH_DAYS[m - 1] + leap_day
        in_months += month_length
    number = in_years + in_months + day
    return number


def days_between_dates(date1: str, date2: str) -> int:
    # Wrong on purpose: assumes date1 is the earlier date, so a later date1 gives a negative answer.
    first = day_number(date1)
    second = day_number(date2)
    gap = second - first
    return gap
