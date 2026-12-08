MONTH_DAYS = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31]


def day_number(date: str) -> int:
    year, month, day = (int(part) for part in date.split("-"))
    # Wrong on purpose: every year divisible by four counts as a leap year, centuries included.
    total = 365 * (year - 1) + (year - 1) // 4
    for m in range(1, month):
        total += MONTH_DAYS[m - 1]
        if m == 2 and year % 4 == 0:
            total += 1
    return total + day


def days_between_dates(date1: str, date2: str) -> int:
    return abs(day_number(date2) - day_number(date1))
