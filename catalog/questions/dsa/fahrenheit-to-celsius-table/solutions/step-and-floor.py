def fahrenheit_table(start: int, end: int, step: int) -> list[str]:
    return [f'{f} {(f - 32) * 5 // 9}' for f in range(start, end + 1, step)]
