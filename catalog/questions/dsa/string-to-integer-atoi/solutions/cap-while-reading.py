def my_atoi(s: str) -> int:
    i, n = 0, len(s)
    while i < n and s[i] == " ":
        i += 1
    sign = 1
    if i < n and s[i] in "+-":
        if s[i] == "-":
            sign = -1
        i += 1
    cap = 2**31
    value = 0
    while i < n and "0" <= s[i] <= "9":
        digit = ord(s[i]) - ord("0")
        grown = value * 10 + digit
        # Past the cap the answer is settled, so the exact number no longer matters.
        value = min(grown, cap)
        i += 1
    answer = max(-cap, min(sign * value, cap - 1))
    return answer
