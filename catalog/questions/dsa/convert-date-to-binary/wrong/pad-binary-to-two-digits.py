def convert_date_to_binary(date: str) -> str:
    year, month, day = date.split("-")
    year_text = bin(int(year))[2:]
    month_bits = bin(int(month))[2:]
    day_bits = bin(int(day))[2:]
    month_text = pad(month_bits)
    day_text = pad(day_bits)
    answer = f"{year_text}-{month_text}-{day_text}"
    return answer


def pad(bits: str) -> str:
    # Wrong on purpose: pads the binary month and day to two digits, as the decimal form does.
    padded = bits.zfill(2)
    return padded
