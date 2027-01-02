def fahrenheit_table(start: int, end: int, step: int) -> list[str]:
    rows = []
    for f in range(start, end + 1, step):
        product = (f - 32) * 5
        c = -18  # low enough for every f from 1 up
        while 9 * (c + 1) <= product:  # does one degree more still fit?
            c += 1
        rows.append(f"{f} {c}")
    return rows
