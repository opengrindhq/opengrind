def my_atoi(s: str) -> int:
    i, n = 0, len(s)
    while i < n and s[i] == " ":
        i += 1
    sign = 1
    if i < n and s[i] in "+-":
        if s[i] == "-":
            sign = -1
        i += 1
    digits = []
    while i < n and "0" <= s[i] <= "9":
        digits.append(s[i])
        i += 1
    if not digits:
        return 0
    value = sign * int("".join(digits))
    return max(-2**31, min(value, 2**31 - 1))
