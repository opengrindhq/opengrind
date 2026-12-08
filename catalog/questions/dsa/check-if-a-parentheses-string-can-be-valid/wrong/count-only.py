def can_be_valid(s: str, locked: str) -> bool:
    # Wrong on purpose: compares counts only, ignoring where the brackets sit.
    n = len(s)
    if n % 2:
        return False
    fixed_open = sum(1 for b, l in zip(s, locked) if l == "1" and b == "(")
    fixed_close = sum(1 for b, l in zip(s, locked) if l == "1" and b == ")")
    return fixed_open <= n // 2 and fixed_close <= n // 2
