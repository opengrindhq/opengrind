def maximum_number(num: str, change: list[int]) -> str:
    digits = list(num)
    start = 0
    while start < len(digits) and change[int(digits[start])] <= int(digits[start]):
        start += 1
    # Map from start on, and stop before the first digit that would drop.
    for i in range(start, len(digits)):
        d = int(digits[i])
        mapped = change[d]
        if mapped < d:
            break
        digits[i] = str(mapped)
    return "".join(digits)
