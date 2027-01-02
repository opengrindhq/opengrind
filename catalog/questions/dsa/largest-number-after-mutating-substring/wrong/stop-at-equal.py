def maximum_number(num: str, change: list[int]) -> str:
    # Wrong on purpose: the run ends at a digit that stays the same, so it never reaches a later digit that grows.
    digits = list(num)
    start = next((i for i, ch in enumerate(digits) if change[int(ch)] > int(ch)), None)
    if start is None:
        return num
    i = start
    while i < len(digits) and change[int(digits[i])] > int(digits[i]):
        digits[i] = str(change[int(digits[i])])
        i += 1
    return "".join(digits)
