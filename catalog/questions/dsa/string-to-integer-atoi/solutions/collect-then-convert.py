def my_atoi(s: str) -> int:
    i, n = 0, len(s)
    while i < n and s[i] == " ":
        i += 1
    sign, digits = 1, []
    if i < n and s[i] in "+-":
        sign = -1 if s[i] == "-" else 1
        i += 1
    while i < n and "0" <= s[i] <= "9":
        digits.append(s[i])
        i += 1
    if not digits:
        return 0
    number = int("".join(digits))
    answer = max(-2**31, min(sign * number, 2**31 - 1))
    return answer
