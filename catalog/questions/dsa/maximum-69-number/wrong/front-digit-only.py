def maximum69_number(num: int) -> int:
    # Wrong on purpose: only looks at the first digit.
    s = str(num)
    if s[0] == "6":
        return int("9" + s[1:])
    return num
