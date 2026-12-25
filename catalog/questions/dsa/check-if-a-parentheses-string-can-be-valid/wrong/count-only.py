def can_be_valid(s: str, locked: str) -> bool:
    # Wrong on purpose: compares counts only, ignoring where the brackets sit.
    n = len(s)
    if n % 2:
        return False
    fixed_open = fixed_close = 0
    for bracket, lock in zip(s, locked):
        if lock == "1" and bracket == "(":
            fixed_open += 1
        if lock == "1" and bracket == ")":
            fixed_close += 1
    return fixed_open <= n // 2 and fixed_close <= n // 2
