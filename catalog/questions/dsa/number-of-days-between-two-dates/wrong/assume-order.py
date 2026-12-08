MONTH_DAYS = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31]


def is_leap(year: int) -> bool:
    return year % 4 == 0 and (year % 100 != 0 or year % 400 == 0)


def day_number(date: str) -> int:
    year, month, day = (int(part) for part in date.split("-"))
    earlier = year - 1
    total = 365 * earlier + earlier // 4 - earlier // 100 + earlier // 400
    for m in range(1, month):
        total += MONTH_DAYS[m - 1]
        if m == 2 and is_leap(year):
            total += 1
    return total + day


def days_between_dates(date1: str, date2: str) -> int:
    # Wrong on purpose: assumes date1 is the earlier date, so a later date1 gives a negative answer.
    return day_number(date2) - day_number(date1)
