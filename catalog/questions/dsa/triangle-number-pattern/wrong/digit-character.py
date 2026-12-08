def triangle_pattern(n: int) -> list[str]:
    # Wrong on purpose: the row number becomes one character, so rows 10 and up come out as symbols.
    return [chr(ord('0') + i) * i for i in range(1, n + 1)]
