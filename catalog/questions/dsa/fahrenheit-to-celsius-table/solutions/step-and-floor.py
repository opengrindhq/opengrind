def fahrenheit_table(start: int, end: int, step: int) -> list[str]:
    rows = []
    for f in range(start, end + 1, step):
        product = (f - 32) * 5
        c = product // 9  # rounds down, below zero too
        rows.append(f"{f} {c}")
    return rows
