def maximum_value(strs: list[str]) -> int:
    values = []
    for s in strs:
        digits_only = s.isdigit()
        value = int(s) if digits_only else len(s)
        values.append(value)
    values.sort()
    return values[-1]
