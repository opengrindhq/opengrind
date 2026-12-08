def max_value(n: str, x: int) -> str:
    # Wrong on purpose: a negative number is scanned with the positive rule.
    digit = str(x)
    start = 1 if n[0] == "-" else 0
    for i in range(start, len(n)):
        if n[i] < digit:
            return n[:i] + digit + n[i:]
    return n + digit
