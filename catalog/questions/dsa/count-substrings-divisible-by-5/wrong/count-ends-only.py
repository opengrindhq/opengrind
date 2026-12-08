def count_divisible_by_five(s: str) -> int:
    # Wrong on purpose: counts only the qualifying digits themselves.
    return sum(1 for ch in s if ch in '05')
