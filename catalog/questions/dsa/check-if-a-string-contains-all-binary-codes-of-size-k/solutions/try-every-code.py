def has_all_codes(s: str, k: int) -> bool:
    for value in range(1 << k):
        code = format(value, f"0{k}b")  # leading zeros keep it k long
        at = s.find(code)
        if at < 0:
            return False
    return True
