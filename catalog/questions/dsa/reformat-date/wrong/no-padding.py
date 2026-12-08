def reformat_date(date: str) -> str:
    months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"]
    day, month, year = date.split()
    month_number = months.index(month) + 1
    return f"{year}-{month_number}-{int(day[:-2])}"
