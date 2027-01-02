def fahrenheit_table(start: int, end: int, step: int) -> list[str]:
    rows = []
    for f in range(start, end + 1, step):
        product = (f - 32) * 5
        c = int(product / 9)  # Wrong on purpose: int() cuts toward zero instead of rounding down.
        rows.append(f"{f} {c}")
    return rows
