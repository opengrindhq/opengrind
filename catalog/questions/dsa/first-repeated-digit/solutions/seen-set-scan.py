def first_repeated_digit(digits: str) -> int:
    seen = set()
    for ch in digits:
        if ch in seen:
            return int(ch)
        seen.add(ch)
    return -1
