def max_value(n: str, x: int) -> str:
    digit = str(x)
    negative = n[0] == "-"
    start = 1 if negative else 0
    for i in range(start, len(n)):
        # A negative number is largest when its size is smallest, so there a bigger digit is the worse one.
        worse = n[i] > digit if negative else n[i] < digit
        if worse:
            return n[:i] + digit + n[i:]
    return n + digit
