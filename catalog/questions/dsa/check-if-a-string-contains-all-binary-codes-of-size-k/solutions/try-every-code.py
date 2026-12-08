def has_all_codes(s: str, k: int) -> bool:
    for value in range(1 << k):
        code = format(value, f"0{k}b")
        if code not in s:
            return False
    return True
