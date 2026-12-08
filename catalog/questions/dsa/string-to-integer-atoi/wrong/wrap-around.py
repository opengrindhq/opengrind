def my_atoi(s: str) -> int:
    # Wrong on purpose: keeps the running value in 32 bits, so a number that is too big wraps around.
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
        value = (value * 10 + (ord(s[i]) - ord("0")) + 2**31) % 2**32 - 2**31
        i += 1
    return sign * value
