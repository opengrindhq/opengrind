def reformat_date(date: str) -> str:
    months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"]
    day_part, month_part, year_part = date.split()
    digits = day_part[:-2]
    day = int(digits)
    place = months.index(month_part)
    month = place + 1
    month_text = to_text(month)
    day_text = to_text(day)
    answer = f"{year_part}-{month_text}-{day_text}"
    return answer


def to_text(number: int) -> str:
    text = str(number)  # wrong: a number below ten stays one digit
    return text
