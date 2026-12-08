def my_atoi(s: str) -> int:
    i, n = 0, len(s)
    while i < n and s[i] == " ":
        i += 1
    sign = 1
    if i < n and s[i] in "+-":
        if s[i] == "-":
            sign = -1
        i += 1
    value = 0
    while i < n and "0" <= s[i] <= "9":
        # Capping at 2^31 keeps the value small and still gives the right clamp at the end.
        value = min(value * 10 + (ord(s[i]) - ord("0")), 2**31)
        i += 1
    return max(-2**31, min(sign * value, 2**31 - 1))
