def max_value(n: str, x: int) -> str:
    digit = str(x)
    if n[0] == "-":
        # A negative number is largest when its size is smallest.
        for i in range(1, len(n)):
            if n[i] > digit:
                return n[:i] + digit + n[i:]
    else:
        for i, d in enumerate(n):
            if d < digit:
                return n[:i] + digit + n[i:]
    return n + digit
