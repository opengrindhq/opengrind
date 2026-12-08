def fahrenheit_table(start: int, end: int, step: int) -> list[str]:
    # Wrong on purpose: int() cuts toward zero instead of rounding down.
    return [f'{f} {int((f - 32) * 5 / 9)}' for f in range(start, end + 1, step)]
