"""Days as the warehouse writes them: YYYY-MM-DD, such as 2027-03-09.

Written that way, with the zeros, two days compare as text in the same order as on the calendar.
"""


class DayError(ValueError):
    """A day the ledger can't read."""


def check_day(text):
    """Returns the day as given if it is a real day written YYYY-MM-DD, or raises DayError."""
    if len(text) != 10 or text[4] != "-" or text[7] != "-":
        raise DayError(f"not a day: {text!r}")
    year, month, day = text[:4], text[5:7], text[8:]
    if not (year.isdigit() and month.isdigit() and day.isdigit()):
        raise DayError(f"not a day: {text!r}")
    if not 1 <= int(month) <= 12 or not 1 <= int(day) <= days_in_month(int(year), int(month)):
        raise DayError(f"no such day: {text!r}")
    return text


def is_day(text):
    try:
        check_day(text)
    except DayError:
        return False
    return True


def days_in_month(year, month):
    if month == 2:
        return 29 if year % 4 == 0 and (year % 100 != 0 or year % 400 == 0) else 28
    return 30 if month in (4, 6, 9, 11) else 31
