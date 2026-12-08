def maximum69_number(num: int) -> int:
    # Wrong on purpose: changes the last six instead of the first one.
    s = str(num)
    i = s.rfind("6")
    if i == -1:
        return num
    return int(s[:i] + "9" + s[i + 1:])
