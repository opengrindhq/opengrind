def convert_date_to_binary(date: str) -> str:
    # Wrong on purpose: pads the binary month and day to two digits, as the decimal form does.
    year, month, day = date.split("-")
    return "-".join([
        bin(int(year))[2:],
        bin(int(month))[2:].zfill(2),
        bin(int(day))[2:].zfill(2),
    ])
