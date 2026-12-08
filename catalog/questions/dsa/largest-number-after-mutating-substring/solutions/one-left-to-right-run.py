def maximum_number(num: str, change: list[int]) -> str:
    digits = list(num)
    start = 0
    while start < len(digits) and change[int(digits[start])] <= int(digits[start]):
        start += 1
    # Map from the first improvement while the table keeps each digit the same or larger.
    i = start
    while i < len(digits) and change[int(digits[i])] >= int(digits[i]):
        digits[i] = str(change[int(digits[i])])
        i += 1
    return "".join(digits)
