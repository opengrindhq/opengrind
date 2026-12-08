def convert_date_to_binary(date: str) -> str:
    year, month, day = date.split("-")
    return "-".join(bin(int(part))[2:] for part in (year, month, day))
