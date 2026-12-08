def maximum_time(time: str) -> str:
    digits = list(time)
    # A first hour digit of 2 needs a second hour digit of 0 to 3, or one that is still hidden.
    if digits[0] == "?":
        digits[0] = "2" if digits[1] in "?0123" else "1"
    if digits[1] == "?":
        digits[1] = "3" if digits[0] == "2" else "9"
    if digits[3] == "?":
        digits[3] = "5"
    if digits[4] == "?":
        digits[4] = "9"
    return "".join(digits)
