def reformat_date(date: str) -> str:
    months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"]
    day_part, month_part, year_part = date.split()
    digits = day_part[:2]  # wrong: a one-digit day has a letter here
    day = int(digits)
    place = months.index(month_part)
    month = place + 1
    month_text = to_text(month)
    day_text = to_text(day)
    answer = f"{year_part}-{month_text}-{day_text}"
    return answer


def to_text(number: int) -> str:
    text = f"{number:02d}"  # a 0 in front when there is one digit
    return text
